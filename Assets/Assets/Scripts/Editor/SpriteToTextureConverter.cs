using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor script để convert Sprite thành Texture2D (dùng cho cursor)
/// Không làm mất sprite gốc
/// </summary>
public class SpriteToTextureConverter : EditorWindow
{
    private Sprite sourceSprite;
    private Texture2D convertedTexture;
    private int targetWidth = 32;
    private int targetHeight = 32;
    private bool keepAspectRatio = true;

    [MenuItem("Tools/Sprite to Texture Converter")]
    public static void ShowWindow()
    {
        GetWindow<SpriteToTextureConverter>("Sprite to Texture");
    }
    
    [MenuItem("Tools/Create Small Cursor Texture (32x32)")]
    public static void CreateSmallCursor()
    {
        // Tự động tạo cursor texture 32x32 từ sprite đang chọn
        Object[] selected = Selection.objects;
        if (selected.Length == 0 || !(selected[0] is Sprite))
        {
            EditorUtility.DisplayDialog("Lỗi", "Vui lòng chọn một Sprite trong Project window!", "OK");
            return;
        }
        
        Sprite sprite = selected[0] as Sprite;
        CreateCursorTexture(sprite, 32, 32, sprite.name + "_Cursor32");
    }
    
    [MenuItem("Tools/Create Small Cursor Texture (24x24)")]
    public static void CreateTinyCursor()
    {
        Object[] selected = Selection.objects;
        if (selected.Length == 0 || !(selected[0] is Sprite))
        {
            EditorUtility.DisplayDialog("Lỗi", "Vui lòng chọn một Sprite trong Project window!", "OK");
            return;
        }
        
        Sprite sprite = selected[0] as Sprite;
        CreateCursorTexture(sprite, 24, 24, sprite.name + "_Cursor24");
    }

    private void OnGUI()
    {
        GUILayout.Label("Convert Sprite to Texture2D for Cursor", EditorStyles.boldLabel);
        GUILayout.Space(10);

        sourceSprite = (Sprite)EditorGUILayout.ObjectField("Source Sprite", sourceSprite, typeof(Sprite), false);

        if (sourceSprite == null)
        {
            EditorGUILayout.HelpBox("Chọn sprite cần convert", MessageType.Info);
            return;
        }

        GUILayout.Space(10);
        EditorGUILayout.LabelField("Target Size (pixels):", EditorStyles.boldLabel);
        
        keepAspectRatio = EditorGUILayout.Toggle("Keep Aspect Ratio", keepAspectRatio);
        
        EditorGUI.BeginChangeCheck();
        targetWidth = EditorGUILayout.IntField("Width", targetWidth);
        if (keepAspectRatio && EditorGUI.EndChangeCheck())
        {
            // Tính height theo aspect ratio
            float aspect = (float)sourceSprite.textureRect.height / sourceSprite.textureRect.width;
            targetHeight = Mathf.RoundToInt(targetWidth * aspect);
        }
        else
        {
            targetHeight = EditorGUILayout.IntField("Height", targetHeight);
        }
        
        // Quick size buttons
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("24x24"))
        {
            targetWidth = 24;
            targetHeight = 24;
        }
        if (GUILayout.Button("32x32"))
        {
            targetWidth = 32;
            targetHeight = 32;
        }
        if (GUILayout.Button("48x48"))
        {
            targetWidth = 48;
            targetHeight = 48;
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        if (GUILayout.Button("Convert to Texture2D"))
        {
            ConvertSpriteToTexture();
        }

        if (convertedTexture != null)
        {
            GUILayout.Space(10);
            EditorGUILayout.LabelField("Converted Texture:", EditorStyles.boldLabel);
            EditorGUILayout.ObjectField(convertedTexture, typeof(Texture2D), false);

            if (GUILayout.Button("Save as New Asset"))
            {
                SaveTextureAsAsset();
            }
        }

        GUILayout.Space(10);
        EditorGUILayout.HelpBox("Cách dùng:\n1. Chọn sprite cần convert\n2. Chọn kích thước target (24x24 hoặc 32x32)\n3. Click 'Convert to Texture2D'\n4. Click 'Save as New Asset' để lưu\n5. Kéo texture đã lưu vào CursorManager\n\nHoặc: Right-click sprite → Tools → Create Small Cursor Texture", MessageType.Info);
    }

    private void ConvertSpriteToTexture()
    {
        if (sourceSprite == null)
        {
            Debug.LogError("Chưa chọn sprite!");
            return;
        }

        convertedTexture = CreateCursorTexture(sourceSprite, targetWidth, targetHeight, sourceSprite.name + "_Cursor");
        
        if (convertedTexture != null)
        {
            Debug.Log($"Đã convert sprite '{sourceSprite.name}' thành Texture2D ({targetWidth}x{targetHeight})");
        }
    }
    
    /// <summary>
    /// Tạo cursor texture với kích thước cố định từ sprite (resize với point filtering để không mờ)
    /// </summary>
    private static Texture2D CreateCursorTexture(Sprite sprite, int targetWidth, int targetHeight, string textureName)
    {
        if (sprite == null)
        {
            Debug.LogError("Sprite is null!");
            return null;
        }

        Texture2D originalTexture = sprite.texture;
        Rect spriteRect = sprite.textureRect;

        try
        {
            // Lấy pixels từ sprite
            Color[] originalPixels = originalTexture.GetPixels(
                (int)spriteRect.x,
                (int)spriteRect.y,
                (int)spriteRect.width,
                (int)spriteRect.height
            );

            // Tạo texture mới với kích thước target
            Texture2D newTexture = new Texture2D(targetWidth, targetHeight, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point; // Point filtering để giữ pixel art sắc nét
            newTexture.wrapMode = TextureWrapMode.Clamp;

            // Resize với nearest neighbor (không mờ)
            Color[] resizedPixels = ResizePixelsNearestNeighbor(
                originalPixels,
                (int)spriteRect.width,
                (int)spriteRect.height,
                targetWidth,
                targetHeight
            );

            newTexture.SetPixels(resizedPixels);
            newTexture.Apply();

            newTexture.name = textureName;
            return newTexture;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Không thể convert sprite '{sprite.name}'. Lỗi: {e.Message}");
            Debug.LogError("Hãy enable 'Read/Write Enabled' trong Import Settings của texture!");
            return null;
        }
    }
    
    /// <summary>
    /// Resize pixels với nearest neighbor (không mờ)
    /// </summary>
    private static Color[] ResizePixelsNearestNeighbor(Color[] sourcePixels, int sourceWidth, int sourceHeight, int targetWidth, int targetHeight)
    {
        Color[] targetPixels = new Color[targetWidth * targetHeight];
        
        float scaleX = (float)sourceWidth / targetWidth;
        float scaleY = (float)sourceHeight / targetHeight;
        
        for (int y = 0; y < targetHeight; y++)
        {
            for (int x = 0; x < targetWidth; x++)
            {
                // Nearest neighbor sampling
                int sourceX = Mathf.RoundToInt(x * scaleX);
                int sourceY = Mathf.RoundToInt(y * scaleY);
                
                sourceX = Mathf.Clamp(sourceX, 0, sourceWidth - 1);
                sourceY = Mathf.Clamp(sourceY, 0, sourceHeight - 1);
                
                targetPixels[y * targetWidth + x] = sourcePixels[sourceY * sourceWidth + sourceX];
            }
        }
        
        return targetPixels;
    }

    private void SaveTextureAsAsset()
    {
        if (convertedTexture == null)
        {
            Debug.LogError("Chưa có texture để lưu!");
            return;
        }

        string defaultName = sourceSprite.name + $"_Cursor{targetWidth}x{targetHeight}";
        string path = EditorUtility.SaveFilePanelInProject(
            "Save Texture2D",
            defaultName,
            "png",
            "Chọn nơi lưu texture"
        );

        if (string.IsNullOrEmpty(path))
            return;

        // Encode texture thành PNG
        byte[] pngData = convertedTexture.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, pngData);

        // Refresh asset database
        AssetDatabase.Refresh();

        // Import lại với settings đúng cho cursor
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        // Load lại texture đã lưu
        convertedTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

        Debug.Log($"Đã lưu texture tại: {path}");
        EditorUtility.DisplayDialog("Thành công", $"Đã lưu texture tại:\n{path}\n\nBây giờ bạn có thể kéo texture này vào CursorManager!", "OK");
    }
}

