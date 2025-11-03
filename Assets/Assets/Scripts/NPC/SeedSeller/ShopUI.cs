using UnityEngine;
using UnityEngine.UI;
using System.Reflection;


public class ShopUI : MonoBehaviour {
   

    [Header("Mode")]
    [SerializeField] private ShopMode mode = ShopMode.Buy;   // <— set Buy/Sell trong Inspector

    [Header("Refs")]
    [SerializeField] private Transform listParent;
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private ShopDatabase shopDB;
    [SerializeField] private ShopManager shopManager; // phải có TryBuyByName / TrySellByName

    [Header("UI Panel")]
    [SerializeField] private GameObject shopPanel;        // panel gốc
    [SerializeField] private Button buttonExit;           // nút thoát

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement; // disable/enable di chuyển khi shop mở
    [SerializeField] private Inventory playerInventory;     // cần nếu bật sellOnlyShowOwned

    [Header("Options")]
    [SerializeField] private bool sellOnlyShowOwned = true;

    [Header("Building Shop")]
    [SerializeField] private BuildingShopDB buildingDB;   // ★ asset chứa list Coop/Barn
    [SerializeField] private BuildingPlacer placer;       // ★ script Build Mode của bạn
    [SerializeField] private Wallet wallet;               // ★ (tuỳ chọn) để check đủ tiền



    void OnEnable() {
        EnsureScrollSetup();
        BuildList();

        if (buttonExit != null) {
            buttonExit.onClick.RemoveAllListeners();
            buttonExit.onClick.AddListener(CloseShop);
        }
    }

    // Đảm bảo listParent có Vertical Layout Group và ContentSizeFitter để scroll
    void EnsureScrollSetup()
    {
        if (listParent == null) return;

        var rt = listParent.GetComponent<RectTransform>();
        if (rt == null) return;

        // Kiểm tra nếu listParent là ScrollRect thay vì Content
        var scrollRect = listParent.GetComponent<ScrollRect>();
        if (scrollRect != null && scrollRect.content != null)
        {
            // Chuyển listParent sang Content thật sự
            listParent = scrollRect.content;
            rt = listParent.GetComponent<RectTransform>();
        }

        // Thêm Vertical Layout Group nếu chưa có
        var layoutGroup = listParent.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = listParent.gameObject.AddComponent<VerticalLayoutGroup>();
            layoutGroup.childForceExpandWidth = true;
            layoutGroup.childControlWidth = true;
            layoutGroup.spacing = 10;
            layoutGroup.padding = new RectOffset(0, 0, 50, 0);
        }

        // Thêm ContentSizeFitter nếu chưa có
        var contentSizeFitter = listParent.GetComponent<ContentSizeFitter>();
        if (contentSizeFitter == null)
        {
            contentSizeFitter = listParent.gameObject.AddComponent<ContentSizeFitter>();
            contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
    }

    // ==== Mở shop ====
    public void OpenShop() {
        if (shopPanel != null) shopPanel.SetActive(true);
        if (playerMovement != null) playerMovement.enabled = false;
        EnsureScrollSetup();
        BuildList();
    }

    // ==== Đóng shop ====
    public void CloseShop() {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = true;
    }

    // ==== Xây UI danh sách item ====
    void BuildList()
    {
        // 0) Clear list cũ
        for (int i = listParent.childCount - 1; i >= 0; i--)
            Destroy(listParent.GetChild(i).gameObject);

        // =========================
        // 1) NHÁNH BUILDING
        // =========================
        if (mode == ShopMode.Building)
        {
            if (!buildingDB)
            {
                Debug.LogWarning("[ShopUI] Chưa gán BuildingShopDB.");
                return;
            }
            if (buildingDB.items == null || buildingDB.items.Count == 0)
            {
                Debug.LogWarning("[ShopUI] BuildingShopDB trống.");
                return;
            }

            foreach (var def in buildingDB.items)
            {
                if (!def) continue;

                var go = Instantiate(itemPrefab, listParent);
                var row = go.GetComponent<ShopRowUI>();
                if (!row) { Debug.LogWarning("[ShopUI] itemPrefab thiếu ShopRowUI."); Destroy(go); continue; }

                // Dùng Setup hiện có của bạn (hiển thị như “Mua”)
                row.Setup(ShopMode.Buy, def.displayName, def.price, def.icon, () =>
                {
                    // (tuỳ chọn) chặn nếu không đủ vàng
                    if (wallet && !wallet.CanAfford(def.price)) { Debug.Log("Không đủ vàng"); return; }

                    // Vào Build Mode và đóng panel
                    placer.StartPlace(def);
                    CloseShop();
                });

                // Nếu ShopRowUI có API phụ (không bắt buộc), có thể gọi thêm:
                // row.SetExtra($"{def.sizeInCells.x}×{def.sizeInCells.y} • Sức chứa {def.capacity}");
                // row.SetInteractable(wallet ? wallet.CanAfford(def.price) : true);
            }
            return; // ĐÃ xử lý xong Building
        }

        // =========================
        // 2) NHÁNH BUY/SELL (giữ nguyên logic cũ)
        // =========================
        if (!listParent || !itemPrefab || !shopDB || shopDB.items == null)
        {
            Debug.LogWarning("[ShopUI] Thiếu tham chiếu hoặc DB rỗng (Buy/Sell).");
            return;
        }

        foreach (var item in shopDB.items)
        {
            if (item == null) continue;

            string name = item.itemName;
            Sprite icon = item.icon;

            int price = 0;
            if (mode == ShopMode.Buy)
            {
                if (!TryGetIntField(item, "buyPrice", out price)) continue;
            }
            else // Sell
            {
                if (!TryGetIntField(item, "sellPrice", out price)) continue;

                if (sellOnlyShowOwned)
                {
                    int have = playerInventory?.slots?.Find(s => s.itemName == name)?.count ?? 0;
                    if (have <= 0) continue;
                }
            }

            var go = Instantiate(itemPrefab, listParent);
            var row = go.GetComponent<ShopRowUI>();
            if (!row) { Debug.LogWarning("[ShopUI] itemPrefab thiếu ShopRowUI."); Destroy(go); continue; }

            if (mode == ShopMode.Buy)
            {
                row.Setup(ShopMode.Buy, name, price, icon, () =>
                {
                    bool ok = shopManager && shopManager.TryBuyByName(name, price);
                    if (!ok) Debug.LogWarning("[ShopUI] Mua không thành công.");
                    else { BuildList(); LoadDataManager.RaiseGoldChanged(); }
                });
            }
            else // Sell
            {
                row.Setup(ShopMode.Sell, name, price, icon, () =>
                {
                    bool ok = shopManager && shopManager.TrySellByName(name, price);
                    if (!ok) Debug.LogWarning("[ShopUI] Bán không thành công.");
                    else { BuildList(); LoadDataManager.RaiseGoldChanged(); }
                });
            }
        }
    }


    // Helper: lấy field int bằng reflection (hỗ trợ cả field lẫn property)
    private bool TryGetIntField(object obj, string fieldOrProp, out int value) {
        value = 0;
        if (obj == null) return false;
        var t = obj.GetType();

        // Field
        var f = t.GetField(fieldOrProp, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (f != null && f.FieldType == typeof(int)) {
            value = (int)f.GetValue(obj);
            return true;
        }

        // Property
        var p = t.GetProperty(fieldOrProp, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (p != null && p.PropertyType == typeof(int)) {
            value = (int)p.GetValue(obj, null);
            return true;
        }

        return false;
    }
}
