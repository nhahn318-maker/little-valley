using UnityEngine;
using System.Collections;

/// <summary>
/// Component xử lý cho gà ăn khi click chuột trái hoặc nhấn F.
/// </summary>
[RequireComponent(typeof(ChickenAI))]
public class ChickenFeeder : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private string feedItemName = "Grain";

    [Header("Visual Effects")]
    [Tooltip("GameObject trái tim trong Chicken prefab. Nếu để trống sẽ tự động tìm 'ChickenHeart' trong children.")]
    [SerializeField] private GameObject heartEffectObject;
    [SerializeField] private float heartDuration = 2f; // Thời gian hiển thị trái tim
    [Header("Message")]
    [Tooltip("Text object trong Chicken prefab (hoặc child). Nếu để trống sẽ tự động tìm 'ChickenMessage' trong children.")]
    [SerializeField] private GameObject messageObject;
    [SerializeField] private float messageDuration = 1f; // Thời gian hiển thị message (1 giây)

    [Header("References")]
    [SerializeField] private ChickenAI chickenAI;
    [SerializeField] private Player player;
    [SerializeField] private SeasonManager seasonManager;
    [SerializeField] private DayAndNightManager dayNightManager;

    private int _lastFedDay = -1; // Ngày cho ăn lần cuối (-1 = chưa cho ăn lần nào)
    private bool _playerInRange = false;
    private Camera _mainCamera;
    private string _saveKey; // Key để lưu PlayerPrefs

    void Reset()
    {
        // Tự động thêm Collider2D nếu chưa có
        var col = GetComponent<Collider2D>();
        if (col == null)
        {
            var circleCol = gameObject.AddComponent<CircleCollider2D>();
            circleCol.isTrigger = true;
            circleCol.radius = interactionRange;
        }
    }

    void Awake()
    {
        if (!chickenAI) chickenAI = GetComponent<ChickenAI>();
        if (!player) player = FindObjectOfType<Player>();
        if (!seasonManager) seasonManager = FindObjectOfType<SeasonManager>();
        if (!dayNightManager) dayNightManager = FindObjectOfType<DayAndNightManager>();
        _mainCamera = Camera.main;

        // Tạo unique key dựa trên vị trí hoặc tên
        _saveKey = $"CHICKEN_FED_{gameObject.GetInstanceID()}";
        LoadLastFedDay();
    }

    private void LoadLastFedDay()
    {
        _lastFedDay = PlayerPrefs.GetInt(_saveKey, -1);
    }

    private void SaveLastFedDay()
    {
        PlayerPrefs.SetInt(_saveKey, _lastFedDay);
        PlayerPrefs.Save();
    }

    void Update()
    {
        CheckPlayerDistance();

        // Kiểm tra input: click chuột trái hoặc nhấn F
        bool shouldInteract = false;
        if (_playerInRange)
        {
            if (Input.GetMouseButtonDown(0))
            {
                // Kiểm tra click có trúng gà không
                Vector3 mouseWorld = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
                mouseWorld.z = 0;
                float distance = Vector2.Distance(mouseWorld, transform.position);
                if (distance <= interactionRange)
                {
                    shouldInteract = true;
                }
            }
            else if (Input.GetKeyDown(interactKey))
            {
                shouldInteract = true;
            }
        }

        if (shouldInteract)
        {
            TryFeedChicken();
        }
    }

    private void CheckPlayerDistance()
    {
        if (!player)
        {
            _playerInRange = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.transform.position);
        _playerInRange = distance <= interactionRange;
    }

    private void TryFeedChicken()
    {
        if (player?.inventory == null) return;

        // Kiểm tra có Grain trong inventory không
        if (!HasGrainInInventory())
        {
            Debug.Log("[ChickenFeeder] Không có Grain trong inventory!");
            return;
        }

        // Kiểm tra đã đủ 1 day chưa
        int currentDay = GetCurrentGameDay();
        if (_lastFedDay >= 0 && currentDay == _lastFedDay)
        {
            // Chưa đủ 1 day, hiển thị message
            ShowMessage("Chicken is full");
            return;
        }

        // Tiêu thụ Grain
        if (!ConsumeGrain())
        {
            Debug.LogWarning("[ChickenFeeder] Không thể tiêu thụ Grain!");
            return;
        }

        // Lưu ngày cho ăn
        _lastFedDay = currentDay;
        SaveLastFedDay();

        // Hiển thị trái tim
        ShowHeartEffect();

        Debug.Log($"[ChickenFeeder] Đã cho {name} ăn Grain! Ngày: {currentDay}");
    }

    /// <summary>
    /// Kiểm tra xem gà có được cho ăn grain ngày hôm trước không.
    /// Chỉ cho phép spawn trứng nếu đã cho ăn đúng ngày hôm trước (không phải cùng ngày).
    /// </summary>
    public bool WasFedYesterday()
    {
        if (_lastFedDay < 0) return false;
        int currentDay = GetCurrentGameDay();
        // Gà được cho ăn ngày hôm trước nếu _lastFedDay == currentDay - 1
        // Không cho phép spawn trứng nếu cho ăn cùng ngày
        return _lastFedDay == currentDay - 1;
    }

    /// <summary>
    /// Lấy ngày cho ăn lần cuối.
    /// </summary>
    public int GetLastFedDay()
    {
        return _lastFedDay;
    }

    private bool HasGrainInInventory()
    {
        if (player?.inventory == null) return false;

        foreach (var slot in player.inventory.slots)
        {
            if (slot.itemName == feedItemName && slot.count > 0)
            {
                return true;
            }
        }
        return false;
    }

    private bool ConsumeGrain()
    {
        if (player?.inventory == null) return false;

        for (int i = 0; i < player.inventory.slots.Count; i++)
        {
            var slot = player.inventory.slots[i];
            if (slot.itemName == feedItemName && slot.count > 0)
            {
                slot.count--;
                if (slot.count == 0)
                {
                    slot.itemName = "";
                    slot.icon = null;
                }
                player.inventory.slots[i] = slot;
                player.inventory.OnChanged?.Invoke();
                return true;
            }
        }
        return false;
    }

    private int GetCurrentGameDay()
    {
        if (dayNightManager == null) return 0;
        double abs = dayNightManager.GetGameSecondsAbsolute();
        return Mathf.FloorToInt((float)(abs / 86400.0)); // 86400 = 1 day in seconds
    }

    private void ShowHeartEffect()
    {
        GameObject heartObj = heartEffectObject;
        
        // Nếu không gán heartEffectObject, tự động tìm "ChickenHeart" trong children
        if (heartObj == null)
        {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
            {
                if (child.name == "ChickenHeart")
                {
                    heartObj = child.gameObject;
                    break;
                }
            }
        }

        if (heartObj == null)
        {
            Debug.Log($"[ChickenFeeder] Không tìm thấy ChickenHeart GameObject!");
            return;
        }

        // Activate GameObject
        heartObj.SetActive(true);

        // Tự động ẩn sau heartDuration giây
        StartCoroutine(HideHeartAfterDelay(heartObj, heartDuration));
    }

    private System.Collections.IEnumerator HideHeartAfterDelay(GameObject heartObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (heartObj != null)
        {
            heartObj.SetActive(false);
        }
    }

    private void ShowMessage(string message)
    {
        GameObject msgObj = messageObject;
        
        // Nếu không gán messageObject, tự động tìm "ChickenMessage" trong children
        if (msgObj == null)
        {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
            {
                if (child.name == "ChickenMessage")
                {
                    msgObj = child.gameObject;
                    break;
                }
            }
        }

        if (msgObj == null)
        {
            Debug.Log($"[ChickenFeeder] Không tìm thấy ChickenMessage GameObject!");
            return;
        }

        // Activate GameObject
        msgObj.SetActive(true);

        // Tìm và set text (nếu có text component)
        var tmpText = msgObj.GetComponent<TMPro.TextMeshProUGUI>();
        if (tmpText == null) tmpText = msgObj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        
        if (tmpText != null)
        {
            tmpText.text = message;
            tmpText.enabled = true;
            tmpText.ForceMeshUpdate();
        }
        else
        {
            var uiText = msgObj.GetComponent<UnityEngine.UI.Text>();
            if (uiText == null) uiText = msgObj.GetComponentInChildren<UnityEngine.UI.Text>();
            
            if (uiText != null)
            {
                uiText.text = message;
                uiText.enabled = true;
            }
            else
            {
                var worldText = msgObj.GetComponent<TMPro.TextMeshPro>();
                if (worldText == null) worldText = msgObj.GetComponentInChildren<TMPro.TextMeshPro>();
                
                if (worldText != null)
                {
                    worldText.text = message;
                    worldText.enabled = true;
                }
            }
        }

        // Tự động ẩn sau messageDuration giây
        StartCoroutine(HideMessageAfterDelay(msgObj, messageDuration));
    }

    private System.Collections.IEnumerator HideMessageAfterDelay(GameObject msgObj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (msgObj != null)
        {
            msgObj.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ vùng tương tác
        Gizmos.color = _playerInRange ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}

