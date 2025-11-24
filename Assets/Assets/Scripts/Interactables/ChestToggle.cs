using UnityEngine;

public class ChestToggle : MonoBehaviour
{
    [Header("Chest Sprites")]
    [SerializeField] private GameObject closedVisual;
    [SerializeField] private GameObject openVisual;
    [Header("Inventory")]
    [SerializeField] private ChestInventory chestInventory;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 1.5f;
    [SerializeField] private Player player;

    private bool isOpen;

    private void Awake()
    {
        if (player == null)
            player = FindObjectOfType<Player>();

        SetState(false);
    }

    public void Interact()
    {
        if (!IsPlayerCloseEnough()) return;

        // Bỏ yêu cầu tay không - có thể mở chest khi cầm bất kỳ item nào
        ToggleState();
    }

    private void ToggleState()
    {
        isOpen = !isOpen;
        SetState(isOpen);

        if (isOpen)
            ChestInventoryUIController.Instance?.Open(chestInventory);
        else
            ChestInventoryUIController.Instance?.Close();
    }

    private void SetState(bool open)
    {
        if (openVisual != null)
            openVisual.SetActive(open);
        if (closedVisual != null)
            closedVisual.SetActive(!open);
        isOpen = open;
    }

    private bool TryGetFarmController(out PlayerFarmController farm)
    {
        farm = FindObjectOfType<PlayerFarmController>();
        return farm != null;
    }

    private bool IsPlayerCloseEnough()
    {
        if (player == null) return true;
        return Vector2.Distance(player.transform.position, transform.position) <= interactDistance;
    }
}

