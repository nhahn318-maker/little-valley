using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerChestInteractor : MonoBehaviour
{
    [SerializeField] private PlayerFarmController farmController;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float interactDistance = 1.5f;
    [SerializeField] private LayerMask chestLayerMask;
    [SerializeField] private string chestTag = "Chest";
    [SerializeField] private bool requireEmptyHands = false;

    private void Awake()
    {
        if (farmController == null)
            farmController = GetComponent<PlayerFarmController>();

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryInteractChest();
        }
    }

    private void TryInteractChest()
    {
        if (targetCamera == null)
        {
            Debug.Log("[PlayerChestInteractor] Camera null");
            return;
        }
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (!IsPointerOverToolbar())
            {
                Debug.Log("[PlayerChestInteractor] Click vào UI ngoài toolbar, bỏ qua");
                return;
            }
        }

        Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = chestLayerMask.value == 0
            ? Physics2D.GetRayIntersection(ray, Mathf.Infinity)
            : Physics2D.GetRayIntersection(ray, Mathf.Infinity, chestLayerMask);
        
        if (hit.collider == null)
        {
            Debug.Log("[PlayerChestInteractor] Raycast không trúng collider nào");
            return;
        }

        Debug.Log($"[PlayerChestInteractor] Raycast trúng: {hit.collider.name}, Tag: {hit.collider.tag}");

        if (!string.IsNullOrEmpty(chestTag) && !hit.collider.CompareTag(chestTag))
        {
            Debug.Log($"[PlayerChestInteractor] Tag không khớp. Cần: {chestTag}, Có: {hit.collider.tag}");
            return;
        }

        float dist = Vector2.Distance(transform.position, hit.collider.transform.position);
        if (!IsCloseEnough(hit.collider.transform.position))
        {
            Debug.Log($"[PlayerChestInteractor] Quá xa. Khoảng cách: {dist:F2}, Cần: <= {interactDistance}");
            return;
        }

        if (requireEmptyHands && farmController != null && !farmController.IsHandsEmpty())
        {
            Debug.Log("[PlayerChestInteractor] Tay đang cầm item, không thể mở");
            return;
        }

        var chest = hit.collider.GetComponentInParent<ChestToggle>();
        if (chest == null)
        {
            Debug.LogWarning($"[PlayerChestInteractor] Không tìm thấy ChestToggle trên {hit.collider.name}");
            return;
        }

        Debug.Log($"[PlayerChestInteractor] Mở chest: {chest.name}");
        chest.Interact();
    }

    private bool IsCloseEnough(Vector3 targetPos)
    {
        return Vector2.Distance(transform.position, targetPos) <= interactDistance;
    }

    private bool IsPointerOverToolbar()
    {
        var farm = farmController != null ? farmController : FindObjectOfType<PlayerFarmController>();
        var toolbar = farm?.GetToolbarRect();
        if (toolbar == null || !toolbar.gameObject.activeInHierarchy) return false;
        var cam = targetCamera != null ? targetCamera : Camera.main;
        return RectTransformUtility.RectangleContainsScreenPoint(toolbar, Input.mousePosition, cam);
    }
}

