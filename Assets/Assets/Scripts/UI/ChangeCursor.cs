using UnityEngine;
using UnityEngine.EventSystems;

namespace Christina.CustomCursor
{
    /// <summary>
    /// Component để đổi cursor khi hover vào UI element (Button, Image, etc.)
    /// Tự động thay đổi cursor khi mouse vào/ra khỏi element
    /// </summary>
    [RequireComponent(typeof(UnityEngine.UI.Graphic))] // Cần Graphic component (Image, Text, etc.) để nhận pointer events
    public class ChangeCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Cursor Settings")]
        [Tooltip("Cursor mode khi hover vào element này")]
        [SerializeField] private ModeOfCursor modeOfCursor = ModeOfCursor.Hand;
        
        [Tooltip("Cursor mode khi rời khỏi element (thường là Default)")]
        [SerializeField] private ModeOfCursor exitMode = ModeOfCursor.Default;

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Đổi cursor ngay khi hover vào
            if (CursorControllerComplex.Instance != null)
            {
                CursorControllerComplex.Instance.SetToMode(modeOfCursor);
            }
            else
            {
                Debug.LogWarning("[ChangeCursor] CursorControllerComplex.Instance is null! Đảm bảo CursorControllerComplex đã được tạo trong scene.");
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Đổi về cursor mặc định khi rời khỏi
            if (CursorControllerComplex.Instance != null)
            {
                CursorControllerComplex.Instance.SetToMode(exitMode);
            }
        }
        
        /// <summary>
        /// Set cursor mode programmatically
        /// </summary>
        public void SetCursorMode(ModeOfCursor mode)
        {
            modeOfCursor = mode;
        }
    }
}

