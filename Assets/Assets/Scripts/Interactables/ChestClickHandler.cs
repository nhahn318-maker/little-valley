using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ChestClickHandler : MonoBehaviour
{
    [SerializeField] private ChestToggle chest;
    [SerializeField] private bool requireEmptyHands = true;

    private PlayerFarmController farmController;

    private void Awake()
    {
        if (chest == null)
            chest = GetComponent<ChestToggle>();
        farmController = FindObjectOfType<PlayerFarmController>();
    }

    private void OnMouseDown()
    {
        if (chest == null) return;
        if (requireEmptyHands && farmController != null && !farmController.IsHandsEmpty())
            return;

        chest.Interact();
    }
}

