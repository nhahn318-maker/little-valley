using UnityEngine;
using Christina.CustomCursor;

/// <summary>
/// Component để đổi cursor khi hover vào GameObject 2D/3D (không phải UI)
/// Dùng cho chest, NPC, và các object trong scene
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ChangeCursorOnMouse : MonoBehaviour
{
    [SerializeField] private ModeOfCursor modeOfCursor = ModeOfCursor.Hand;
    
    private void OnMouseEnter()
    {
        if (CursorControllerComplex.Instance != null)
        {
            CursorControllerComplex.Instance.SetToMode(modeOfCursor);
        }
    }
    
    private void OnMouseExit()
    {
        if (CursorControllerComplex.Instance != null)
        {
            CursorControllerComplex.Instance.SetToMode(ModeOfCursor.Default);
        }
    }
}


