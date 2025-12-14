using UnityEngine;

namespace Christina.CustomCursor
{
    public class CursorController : MonoBehaviour
    {
        [Header("Cursor Texture")]
        [Tooltip("Cursor mặc định - kéo Texture2D vào đây")]
        [SerializeField] private Texture2D cursorTextureDefault;

        [Header("Cursor Settings")]
        [Tooltip("Điểm anchor của cursor (thường là góc trên trái (0, 0))")]
        [SerializeField] private Vector2 clickPosition = Vector2.zero;
        
        void Start()
        {
            if (cursorTextureDefault != null)
            {
                Vector2 hotspot = clickPosition;
                hotspot.x = Mathf.Clamp(hotspot.x, 0, cursorTextureDefault.width);
                hotspot.y = Mathf.Clamp(hotspot.y, 0, cursorTextureDefault.height);
                
                Cursor.SetCursor(cursorTextureDefault, hotspot, CursorMode.Auto);
            }
            else
            {
                Debug.LogWarning("[CursorController] Chưa gán cursor texture!");
            }
        }
    }
}

