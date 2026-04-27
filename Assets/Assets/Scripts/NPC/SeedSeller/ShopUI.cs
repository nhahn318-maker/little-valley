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
    [SerializeField] private GameObject upgradeHouseButtonPrefab; // Prefab button upgrade house



    void Awake()
    {
        // Setup exit button listener trong Awake để đảm bảo luôn hoạt động
        if (buttonExit != null)
        {
            buttonExit.onClick.RemoveAllListeners();
            buttonExit.onClick.AddListener(CloseShop);
        }
        else
        {
            Debug.LogWarning("[ShopUI] buttonExit chưa được gán trong Inspector!");
        }
    }

    void OnEnable() {
		Debug.Log("[ShopUI] OnEnable -> EnsureScrollSetup + BuildList");
        EnsureScrollSetup();
		BuildList();

        // Đảm bảo exit button listener luôn được setup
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
        
        // Đảm bảo exit button listener được setup khi mở shop
        if (buttonExit != null) {
            buttonExit.onClick.RemoveAllListeners();
            buttonExit.onClick.AddListener(CloseShop);
        }
        
		Debug.Log("[ShopUI] OpenShop -> EnsureScrollSetup + BuildList");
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
		Debug.Log($"[ShopUI] BuildList start. Mode={mode}");
		// 0) Clear list cũ
		if (listParent == null)
		{
			Debug.LogWarning("[ShopUI] listParent NULL.");
			return;
		}
		Debug.Log($"[ShopUI] Clearing old children: {listParent.childCount}");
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
			Debug.Log($"[ShopUI] Building items count = {buildingDB.items.Count}");

			foreach (var def in buildingDB.items)
            {
                if (!def) continue;

                var go = Instantiate(itemPrefab, listParent);
                var row = go.GetComponent<ShopRowUI>();
                if (!row) { Debug.LogWarning("[ShopUI] itemPrefab thiếu ShopRowUI."); Destroy(go); continue; }

                // Dùng Setup hiện có của bạn (hiển thị như "Mua")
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
			
			// Thêm button upgrade house sau danh sách building
			AddUpgradeHouseButton();
			
			SnapScrollToTop();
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
		Debug.Log($"[ShopUI] ShopDB items length = {shopDB.items.Length}");

		int created = 0;
		foreach (var item in shopDB.items)
        {
            if (item == null) continue;

            string name = item.GetDisplayName(); // Dùng displayName để hiển thị
            string itemNameForLogic = item.itemName; // Giữ itemName cho logic
            Sprite icon = item.icon;

            int price = 0;
            if (mode == ShopMode.Buy)
            {
				if (!TryGetIntField(item, "buyPrice", out price)) { Debug.LogWarning($"[ShopUI] Item '{name}' thiếu buyPrice."); continue; }
            }
            else // Sell
            {
				if (!TryGetIntField(item, "sellPrice", out price)) { Debug.LogWarning($"[ShopUI] Item '{name}' thiếu sellPrice."); continue; }

                if (sellOnlyShowOwned)
                {
                    // Dùng itemNameForLogic để tìm trong inventory (phải khớp chính xác)
                    int have = playerInventory?.slots?.Find(s => s.itemName == itemNameForLogic)?.count ?? 0;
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
                    // Dùng itemNameForLogic cho logic mua (phải khớp chính xác)
                    bool ok = shopManager && shopManager.TryBuyByName(itemNameForLogic, price);
                    if (!ok) Debug.LogWarning("[ShopUI] Mua không thành công.");
                    else { BuildList(); LoadDataManager.RaiseGoldChanged(); }
                });
            }
            else // Sell
            {
                row.Setup(ShopMode.Sell, name, price, icon, () =>
                {
                    // Dùng itemNameForLogic cho logic bán (phải khớp chính xác)
                    bool ok = shopManager && shopManager.TrySellByName(itemNameForLogic, price);
                    if (!ok) Debug.LogWarning("[ShopUI] Bán không thành công.");
                    else { BuildList(); LoadDataManager.RaiseGoldChanged(); }
                });
            }
			created++;
		}
		SnapScrollToTop();
		Debug.Log($"[ShopUI] BuildList done. Created rows = {created}");
    }

	// Đưa ScrollRect về đầu danh sách để tránh nội dung bị tuột xuống lần mở đầu
	private void SnapScrollToTop()
	{
		var rt = listParent as RectTransform;
		if (rt == null) return;
		var scrollRect = rt.GetComponentInParent<ScrollRect>();
		StartCoroutine(SnapScrollToTopNextFrame(rt, scrollRect));
	}

	private System.Collections.IEnumerator SnapScrollToTopNextFrame(RectTransform content, ScrollRect scrollRect)
	{
		// Chờ 2 frame để Unity hoàn tất mọi layout/calculation (ContentSizeFitter, VLG, masks)
		yield return null;
		yield return null;
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		if (scrollRect != null)
		{
			// Ép cấu hình an toàn (tránh tụt do inertia/elastic)
			scrollRect.movementType = ScrollRect.MovementType.Clamped;
			scrollRect.inertia = false;
			scrollRect.StopMovement();
			scrollRect.verticalNormalizedPosition = 1f; // top
		}
		// đảm bảo Content không bị offset âm
		content.anchoredPosition = new Vector2(content.anchoredPosition.x, 0f);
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
    
    /// <summary>
    /// Thêm button upgrade house vào danh sách
    /// </summary>
    private void AddUpgradeHouseButton()
    {
        if (HouseUpgradeManager.Instance == null)
        {
            Debug.LogWarning("[ShopUI] HouseUpgradeManager.Instance is null, không thể thêm button upgrade house");
            return;
        }
        
        // Kiểm tra đã upgrade chưa
        if (HouseUpgradeManager.Instance.GetCurrentLevel() >= 2)
        {
            // Đã upgrade rồi, không hiển thị button
            return;
        }
        
        // Dùng itemPrefab hoặc upgradeHouseButtonPrefab nếu có
        GameObject buttonPrefab = upgradeHouseButtonPrefab != null ? upgradeHouseButtonPrefab : itemPrefab;
        if (buttonPrefab == null)
        {
            Debug.LogWarning("[ShopUI] Không có prefab để tạo button upgrade house");
            return;
        }
        
        var go = Instantiate(buttonPrefab, listParent);
        var row = go.GetComponent<ShopRowUI>();
        if (!row)
        {
            Debug.LogWarning("[ShopUI] Prefab thiếu ShopRowUI component, không thể tạo button upgrade house");
            Destroy(go);
            return;
        }
        
        // Setup button upgrade house
        row.Setup(ShopMode.Buy, "Upgrade House", 100, null, () =>
        {
            if (HouseUpgradeManager.Instance != null)
            {
                bool success = HouseUpgradeManager.Instance.UpgradeHouse();
                if (success)
                {
                    Debug.Log("[ShopUI] ✅ Đã upgrade house thành công!");
                    CloseShop();
                }
                else
                {
                    Debug.LogWarning("[ShopUI] Không thể upgrade house! Kiểm tra điều kiện: 1 SmallRock, 1 Wood, 100 Gold");
                }
            }
        });
        
        Debug.Log("[ShopUI] Đã thêm button upgrade house vào danh sách");
    }
}
