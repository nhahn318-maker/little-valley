using UnityEngine;

public class NPCShopTrigger : MonoBehaviour {
    [Header("Config")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject interactHint; // optional: Text "Nhấn E..."
    [SerializeField] private GameObject shopPanel;    // gắn ShopPanel trong Canvas

    private bool inside;

    void Reset()
    {
        // Thêm BoxCollider2D mặc định
        var col = GetComponent<Collider2D>();
        if (col == null) col = gameObject.AddComponent<BoxCollider2D>();
        if (col is BoxCollider2D box) box.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inside = true;
            if (interactHint) interactHint.SetActive(true);
            Debug.Log($"[Shop] Player vào vùng tương tác của {name}.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            inside = false;
            if (interactHint) interactHint.SetActive(false);
            if (shopPanel) shopPanel.SetActive(false); // auto tắt khi rời vùng
            Debug.Log($"[Shop] Player rời vùng tương tác của {name}.");
        }
    }

    void Update()
    {
        if (!inside) return;

        if (Input.GetKeyDown(interactKey))
        {
            if (shopPanel != null)
            {
                bool active = !shopPanel.activeSelf;
                shopPanel.SetActive(active);
                Debug.Log(active ? "[Shop] Mở UI Shop" : "[Shop] Đóng UI Shop");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        var col = GetComponent<BoxCollider2D>();
        if (col && col.isTrigger)
        {
            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.2f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(col.offset, col.size);
            Gizmos.color = new Color(0.2f, 1f, 0.4f, 1f);
            Gizmos.DrawWireCube(col.offset, col.size);
        }
    }
}
