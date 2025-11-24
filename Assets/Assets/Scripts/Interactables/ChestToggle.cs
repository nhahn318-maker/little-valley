using UnityEngine;

public class ChestToggle : MonoBehaviour
{
    [Header("Chest Sprites")]
    [SerializeField] private GameObject closedVisual;
    [SerializeField] private GameObject openVisual;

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

        if (TryGetFarmController(out var farm) && !farm.IsHandsEmpty())
            return;

        ToggleState();
    }

    private void ToggleState()
    {
        isOpen = !isOpen;
        SetState(isOpen);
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

