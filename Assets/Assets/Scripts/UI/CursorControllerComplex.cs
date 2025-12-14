using UnityEngine;

namespace Christina.CustomCursor
{
    public class CursorControllerComplex : MonoBehaviour
    {
        public static CursorControllerComplex Instance { get; private set; }

        [Header("Cursor Textures")]
        [Tooltip("Cursor mặc định (mũi tên) - kéo Texture2D vào đây")]
        [SerializeField] private Texture2D cursorTextureDefault;
        
        [Tooltip("Cursor bàn tay (hand) - dùng khi hover vào object có thể click - kéo Texture2D vào đây")]
        [SerializeField] private Texture2D cursorTextureHand;

        [Header("Cursor Settings")]
        [Tooltip("Điểm anchor của cursor (thường là góc trên trái (0, 0))")]
        [SerializeField] private Vector2 clickPosition = Vector2.zero;
        
        [Header("Cursor Size Fix")]
        [Tooltip("⚠️ QUAN TRỌNG: Unity tự scale cursor theo DPI!\n\nGiải pháp: Tạo texture LỚN (128x128 hoặc 256x256) nhưng vẽ cursor NHỎ ở giữa, phần còn lại transparent.\n\nAuto Crop Transparent: Tự động cắt phần transparent xung quanh cursor để cursor nhỏ hơn\n✅ BẬT nếu texture có nhiều transparent area xung quanh cursor")]
        [SerializeField] private bool autoCropTransparent = true;

        private Texture2D defaultCursor;
        private Texture2D handCursor;
        
        // Lưu offset sau khi crop để điều chỉnh hotspot
        private Vector2 defaultCursorCropOffset = Vector2.zero;
        private Vector2 handCursorCropOffset = Vector2.zero;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            // Khởi tạo cursors từ Texture2D
            InitializeCursors();
            
            // Set cursor mặc định
            SetToMode(ModeOfCursor.Default);
        }

        /// <summary>
        /// Khởi tạo cursors từ Texture2D
        /// </summary>
        private void InitializeCursors()
        {
            // Default cursor
            if (cursorTextureDefault != null)
            {
                if (autoCropTransparent)
                {
                    defaultCursor = CropTransparent(cursorTextureDefault, out defaultCursorCropOffset);
                }
                else
                {
                    defaultCursor = cursorTextureDefault;
                    defaultCursorCropOffset = Vector2.zero;
                }
            }

            // Hand cursor
            if (cursorTextureHand != null)
            {
                if (autoCropTransparent)
                {
                    handCursor = CropTransparent(cursorTextureHand, out handCursorCropOffset);
                }
                else
                {
                    handCursor = cursorTextureHand;
                    handCursorCropOffset = Vector2.zero;
                }
            }
        }

        /// <summary>
        /// Crop texture để loại bỏ phần transparent xung quanh cursor
        /// </summary>
        private Texture2D CropTransparent(Texture2D texture, out Vector2 cropOffset)
        {
            if (texture == null)
            {
                cropOffset = Vector2.zero;
                return null;
            }

            try
            {
                Color[] pixels = texture.GetPixels();
                int width = texture.width;
                int height = texture.height;

                // Tìm bounding box của phần không trong suốt
                int minX = width, minY = height, maxX = 0, maxY = 0;
                bool hasVisiblePixels = false;

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Color pixel = pixels[y * width + x];
                        if (pixel.a > 0.01f) // Có alpha > 1%
                        {
                            hasVisiblePixels = true;
                            minX = Mathf.Min(minX, x);
                            minY = Mathf.Min(minY, y);
                            maxX = Mathf.Max(maxX, x);
                            maxY = Mathf.Max(maxY, y);
                        }
                    }
                }

                // Nếu không có pixel nào visible, trả về texture gốc
                if (!hasVisiblePixels)
                {
                    cropOffset = Vector2.zero;
                    return texture;
                }

                // Crop texture
                int cropWidth = maxX - minX + 1;
                int cropHeight = maxY - minY + 1;

                // Tính offset sau khi crop (để điều chỉnh hotspot)
                cropOffset = new Vector2(minX, height - maxY - 1); // Unity texture: y=0 ở dưới

                // Nếu crop không làm giảm kích thước đáng kể, không cần crop
                if (cropWidth >= width * 0.9f && cropHeight >= height * 0.9f)
                {
                    cropOffset = Vector2.zero;
                    return texture;
                }

                // Tạo texture mới với kích thước đã crop
                Texture2D croppedTexture = new Texture2D(cropWidth, cropHeight, TextureFormat.RGBA32, false);
                croppedTexture.filterMode = FilterMode.Point;
                croppedTexture.wrapMode = TextureWrapMode.Clamp;
                croppedTexture.anisoLevel = 0;

                // Copy pixels từ vùng đã crop
                Color[] croppedPixels = new Color[cropWidth * cropHeight];
                for (int y = 0; y < cropHeight; y++)
                {
                    for (int x = 0; x < cropWidth; x++)
                    {
                        int sourceX = minX + x;
                        int sourceY = minY + y;
                        croppedPixels[y * cropWidth + x] = pixels[sourceY * width + sourceX];
                    }
                }

                croppedTexture.SetPixels(croppedPixels);
                croppedTexture.Apply();

                Debug.Log($"[CursorControllerComplex] Đã crop texture từ {width}x{height} → {cropWidth}x{cropHeight} (loại bỏ transparent area)");
                return croppedTexture;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[CursorControllerComplex] Không thể crop texture: {e.Message}");
                cropOffset = Vector2.zero;
                return texture;
            }
        }

        public void SetToMode(ModeOfCursor modeOfCursor)
        {
            Texture2D cursorToUse = null;
            Vector2 cropOffset = Vector2.zero;

            switch (modeOfCursor)
            {
                case ModeOfCursor.Default:
                    cursorToUse = defaultCursor;
                    cropOffset = defaultCursorCropOffset;
                    break;
                case ModeOfCursor.Hand:
                    cursorToUse = handCursor;
                    cropOffset = handCursorCropOffset;
                    break;
                default:
                    cursorToUse = defaultCursor;
                    cropOffset = defaultCursorCropOffset;
                    break;
            }

            if (cursorToUse != null)
            {
                // Tính hotspot với offset sau khi crop
                Vector2 hotspot = clickPosition;
                
                // Điều chỉnh hotspot theo crop offset
                hotspot.x += cropOffset.x;
                hotspot.y += cropOffset.y;
                
                hotspot.x = Mathf.Clamp(hotspot.x, 0, cursorToUse.width);
                hotspot.y = Mathf.Clamp(hotspot.y, 0, cursorToUse.height);
                
                Debug.Log($"[CursorControllerComplex] Set cursor: {modeOfCursor}, Texture size: {cursorToUse.width}x{cursorToUse.height}, Hotspot: {hotspot}, Crop offset: {cropOffset}");
                
                // Dùng Auto mode để đảm bảo cursor di chuyển theo con trỏ
                Cursor.SetCursor(cursorToUse, hotspot, CursorMode.Auto);
            }
            else
            {
                Debug.LogWarning($"[CursorControllerComplex] Không tìm thấy cursor texture cho mode: {modeOfCursor}");
                // Reset về cursor mặc định của Unity nếu không có texture
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }
        
        /// <summary>
        /// Lấy texture gốc (chưa crop) để tính hotspot
        /// </summary>
        private Texture2D GetOriginalTexture(ModeOfCursor modeOfCursor)
        {
            switch (modeOfCursor)
            {
                case ModeOfCursor.Default:
                    return cursorTextureDefault;
                case ModeOfCursor.Hand:
                    return cursorTextureHand;
                default:
                    return cursorTextureDefault;
            }
        }
    }


    public enum ModeOfCursor
    {
        Default,    // Cursor mặc định (mũi tên)
        Hand        // Cursor bàn tay (dùng khi hover vào object có thể click)
    }
}

