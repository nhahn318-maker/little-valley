# Hướng Dẫn Sprite Swap Button
## Button có 2 sprite, chuyển đổi khi click

---

## 📋 TỔNG QUAN

Script `SpriteSwapButton.cs` cho phép button có 2 sprite:
- **Sprite 1**: Sprite bình thường
- **Sprite 2**: Sprite khi click (sau đó tự động về sprite 1)

**Tính năng**:
- ✅ Chuyển sprite khi click
- ✅ Fade animation khi swap
- ✅ Tự động revert về sprite 1
- ✅ Hover effect (optional)
- ✅ Sound effect (optional)

---

## 🚀 CÁCH SỬ DỤNG

### Bước 1: Chuẩn bị Sprites

1. **Có 2 sprites**:
   - `button_normal.png` - Sprite bình thường
   - `button_clicked.png` - Sprite khi click

2. **Import vào Unity**:
   - Kéo 2 sprites vào Project
   - Đảm bảo sprites có cùng kích thước

---

### Bước 2: Setup Button

1. **Tạo Button** (nếu chưa có):
   - `GameObject → UI → Button`
   - Đặt tên: `Button_NewMap` (hoặc tên khác)

2. **Thêm SpriteSwapButton Component**:
   - Chọn Button
   - `Add Component` → tìm `Sprite Swap Button`
   - Thêm vào button

3. **Cấu hình**:
   - **Button**: Kéo Button component vào (hoặc để tự động)
   - **Button Image**: Kéo Image component vào (hoặc để tự động)
   - **Normal Sprite**: Kéo sprite bình thường vào
   - **Clicked Sprite**: Kéo sprite khi click vào
   - **Swap Duration**: `0.2` (thời gian fade khi swap - chỉ dùng nếu Use Fade Animation = true)
   - **Use Fade Animation**: ❌ (tắt fade để sprite không bị mờ)
   - **Auto Revert**: ✅ (tự động về sprite 1)
   - **Revert Delay**: `0.3` (delay trước khi revert)

---

### Bước 3: Setup Action

#### **Cách 1: Dùng UnityEvent (Inspector)**

1. Trong `SpriteSwapButton` component, tìm section **"Action"**
2. Click `+` trong **On Button Clicked**
3. Kéo GameObject có script cần gọi vào
4. Chọn method cần gọi

**Ví dụ**: Gọi `MainMenuManager.OnNewMapClicked()`
- Kéo `MainMenuManager` GameObject vào
- Chọn method: `MainMenuManager → OnNewMapClicked()`

#### **Cách 2: Dùng Code**

```csharp
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("Sprite Swap Buttons")]
    [SerializeField] private SpriteSwapButton buttonNewMap;
    [SerializeField] private SpriteSwapButton buttonLoadMap;
    [SerializeField] private SpriteSwapButton buttonExit;

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (buttonNewMap != null)
            buttonNewMap.SetOnClickAction(OnNewMapClicked);
        
        if (buttonLoadMap != null)
            buttonLoadMap.SetOnClickAction(OnLoadMapClicked);
        
        if (buttonExit != null)
            buttonExit.SetOnClickAction(OnExitClicked);
    }

    private void OnNewMapClicked()
    {
        Debug.Log("[MainMenu] New Map clicked");
        SceneManager.LoadScene("PlayScene");
    }

    private void OnLoadMapClicked()
    {
        Debug.Log("[MainMenu] Load Map clicked");
        SceneManager.LoadScene("PlayScene");
    }

    private void OnExitClicked()
    {
        Debug.Log("[MainMenu] Exit clicked");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
```

---

### Bước 4: Setup Hover Effect (Optional)

1. **Enable Hover Effect**:
   - Trong `SpriteSwapButton`, tìm section **"Hover Effect"**
   - ✅ **Enable Hover Effect**
   - **Hover Color**: Màu khi hover (ví dụ: vàng nhạt)
   - **Normal Color**: Màu bình thường (trắng)

2. **Test**:
   - Hover vào button → màu thay đổi
   - Click button → chuyển sang sprite 2
   - Sau 0.3s → về sprite 1

---

### Bước 5: Setup Sound (Optional)

1. **Tạo AudioSource**:
   - Tạo empty GameObject: `AudioManager_MainMenu`
   - Thêm component `Audio Source`
   - Set `Play On Awake` = false

2. **Import Sound Effect**:
   - Import file: `button_click.wav`
   - Kéo vào Project

3. **Gán vào SpriteSwapButton**:
   - Chọn Button có `SpriteSwapButton`
   - Kéo `AudioSource` vào field **Audio Source**
   - Kéo sound clip vào field **Click Sound**

---

## 🎨 CÁC TÙY CHỌN

### Option 1: Instant Swap (Không fade) - Khuyên dùng
- **Use Fade Animation**: ❌
- **Hiệu ứng**: Swap ngay lập tức, sprite không bị mờ
- **Nhanh, responsive, rõ ràng**

### Option 2: Fade Animation
- **Use Fade Animation**: ✅
- **Swap Duration**: `0.2` giây
- **Hiệu ứng**: Fade out → Swap sprite → Fade in
- **Mượt mà, chuyên nghiệp**

### Option 3: Không Auto Revert
- **Auto Revert**: ❌
- **Hiệu ứng**: Giữ sprite 2 sau khi click
- **Dùng cho toggle buttons**

---

## 📝 VÍ DỤ HOÀN CHỈNH

### Setup Main Menu với SpriteSwapButton

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Sprite Swap Buttons")]
    [SerializeField] private SpriteSwapButton buttonNewMap;
    [SerializeField] private SpriteSwapButton buttonLoadMap;
    [SerializeField] private SpriteSwapButton buttonExit;
    
    [Header("Settings")]
    [SerializeField] private string playSceneName = "PlayScene";

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        // New Map Button
        if (buttonNewMap != null)
        {
            buttonNewMap.SetOnClickAction(OnNewMapClicked);
        }
        
        // Load Map Button
        if (buttonLoadMap != null)
        {
            buttonLoadMap.SetOnClickAction(OnLoadMapClicked);
        }
        
        // Exit Button
        if (buttonExit != null)
        {
            buttonExit.SetOnClickAction(OnExitClicked);
        }
    }

    private void OnNewMapClicked()
    {
        Debug.Log("[MainMenu] New Map clicked");
        SceneManager.LoadScene(playSceneName);
    }

    private void OnLoadMapClicked()
    {
        Debug.Log("[MainMenu] Load Map clicked");
        SceneManager.LoadScene(playSceneName);
    }

    private void OnExitClicked()
    {
        Debug.Log("[MainMenu] Exit clicked");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
```

---

## 🔧 TROUBLESHOOTING

### Vấn đề 1: Sprite không chuyển

**Nguyên nhân**:
- Chưa gán sprites
- Button Image component không có
- Sprite bị null

**Giải pháp**:
1. Kiểm tra **Normal Sprite** và **Clicked Sprite** đã được gán
2. Kiểm tra **Button Image** đã được gán
3. Kiểm tra Image component có trong Button

### Vấn đề 2: Sprite không revert về sprite 1

**Nguyên nhân**:
- `Auto Revert` = false
- `Revert Delay` quá dài
- Animation bị interrupt

**Giải pháp**:
1. Kiểm tra **Auto Revert** = ✅
2. Giảm **Revert Delay** xuống 0.1-0.3s
3. Đảm bảo không có code khác thay đổi sprite

### Vấn đề 3: Fade animation bị giật

**Nguyên nhân**:
- Swap Duration quá ngắn
- Frame rate thấp

**Giải pháp**:
1. Tăng **Swap Duration** lên 0.3-0.5s
2. Tối ưu game performance
3. Hoặc dùng instant swap (set duration = 0)

### Vấn đề 4: Hover effect không hoạt động

**Nguyên nhân**:
- `Enable Hover Effect` = false
- Button Image không có
- Color không được set

**Giải pháp**:
1. Kiểm tra **Enable Hover Effect** = ✅
2. Kiểm tra **Button Image** đã được gán
3. Kiểm tra **Hover Color** và **Normal Color** đã được set

---

## 💡 TIPS & BEST PRACTICES

1. **Swap Duration**:
   - Ngắn (0.1-0.2s): Nhanh, responsive
   - Vừa (0.2-0.3s): Cân bằng, mượt mà (khuyên dùng)
   - Dài (0.3-0.5s): Nổi bật, nhưng có thể chậm

2. **Revert Delay**:
   - Ngắn (0.1-0.2s): Nhanh, có thể không kịp thấy sprite 2
   - Vừa (0.3-0.5s): Cân bằng (khuyên dùng)
   - Dài (0.5-1s): Rõ ràng, nhưng có thể chậm

3. **Sprite Design**:
   - 2 sprites nên có cùng kích thước
   - Sprite 2 nên có sự khác biệt rõ ràng (màu sắc, highlight, etc.)
   - Có thể dùng cùng sprite nhưng thêm effect (glow, shadow, etc.)

4. **Use Cases**:
   - **Main Menu Buttons**: Auto revert = true
   - **Toggle Buttons**: Auto revert = false
   - **State Buttons**: Auto revert = false, manual control

---

## 🎯 SO SÁNH VỚI ANIMATEDBUTTON

| Tính năng | AnimatedButton | SpriteSwapButton |
|-----------|----------------|------------------|
| Animation | Scale/Bounce/Shake/Pulse | Sprite Swap |
| Sprites | 1 sprite | 2 sprites |
| Visual Change | Transform scale | Sprite change |
| Use Case | General buttons | Buttons cần visual change rõ ràng |
| Performance | Tốt | Tốt |

**Khi nào dùng**:
- **AnimatedButton**: Khi muốn animation đơn giản (scale, bounce)
- **SpriteSwapButton**: Khi muốn thay đổi sprite rõ ràng (pressed state, toggle state)

---

## ✅ CHECKLIST

### Setup SpriteSwapButton:
- [ ] Có 2 sprites (normal, clicked)
- [ ] Thêm `SpriteSwapButton` component vào button
- [ ] Gán Normal Sprite và Clicked Sprite
- [ ] Setup action (UnityEvent hoặc code)
- [ ] Test sprite swap hoạt động
- [ ] Test auto revert hoạt động

### Optional:
- [ ] Thêm hover effect
- [ ] Thêm sound effect
- [ ] Tùy chỉnh swap duration
- [ ] Tùy chỉnh revert delay
- [ ] Test trên nhiều resolutions

---

## 🎯 KẾT QUẢ

Sau khi setup, button sẽ:
- ✅ Chuyển sang sprite 2 khi click
- ✅ Tự động về sprite 1 sau delay
- ✅ Có fade animation mượt mà
- ✅ Có hover effect (nếu enable)
- ✅ Có sound effect (nếu setup)
- ✅ Trigger action khi click

**Chúc bạn thành công!** 🎮✨

