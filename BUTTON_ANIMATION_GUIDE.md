# Hướng Dẫn Button Animation
## Cách sử dụng AnimatedButton cho Main Menu

---

## 📋 TỔNG QUAN

Script `AnimatedButton.cs` cho phép button có animation khi click, và trigger action sau khi animation kết thúc.

**Tính năng**:
- ✅ Animation khi click (Scale, Bounce, Shake, Pulse)
- ✅ Animation khi hover
- ✅ Trigger action sau animation
- ✅ Sound effect khi click
- ✅ Tránh double click

---

## 🚀 CÁCH SỬ DỤNG

### Bước 1: Thêm AnimatedButton vào Button

1. **Chọn Button** trong scene (ví dụ: `Button_NewMap`)

2. **Thêm Component**:
   - Click `Add Component`
   - Tìm `Animated Button` (hoặc gõ `AnimatedButton`)
   - Thêm vào button

3. **Cấu hình**:
   - **Button**: Kéo Button component vào (hoặc để tự động tìm)
   - **Animation Type**: Chọn loại animation
     - `Scale`: Scale down khi click (mặc định)
     - `Bounce`: Bounce effect
     - `Shake`: Shake effect
     - `Pulse`: Pulse effect
   - **Animation Duration**: Thời gian animation (mặc định: 0.2s)
   - **Click Scale**: Scale khi click (mặc định: 0.9)
   - **Hover Scale**: Scale khi hover (mặc định: 1.1)
   - **Wait For Animation**: ✅ Đợi animation xong mới trigger action

---

### Bước 2: Setup Action

Có 2 cách để setup action:

#### **Cách 1: Dùng UnityEvent (Inspector)**

1. Trong `AnimatedButton` component, tìm section **"Action"**
2. Click `+` trong **On Button Clicked**
3. Kéo GameObject có script cần gọi vào
4. Chọn method cần gọi

**Ví dụ**: Gọi `MainMenuManager.OnNewMapClicked()`
- Kéo `MainMenuManager` GameObject vào
- Chọn method: `MainMenuManager → OnNewMapClicked()`

#### **Cách 2: Dùng Code**

Trong `MainMenuManager.cs`, thay vì dùng `button.onClick.AddListener()`, dùng:

```csharp
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("Animated Buttons")]
    [SerializeField] private AnimatedButton buttonNewMap;
    [SerializeField] private AnimatedButton buttonLoadMap;
    [SerializeField] private AnimatedButton buttonExit;

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        // Setup action cho AnimatedButton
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

### Bước 3: Setup Sound (Optional)

1. **Tạo AudioSource**:
   - Tạo empty GameObject: `AudioManager_MainMenu`
   - Thêm component `Audio Source`
   - Set `Play On Awake` = false

2. **Import Sound Effect**:
   - Import file: `button_click.wav` (hoặc format khác)
   - Kéo vào Project

3. **Gán vào AnimatedButton**:
   - Chọn Button có `AnimatedButton`
   - Kéo `AudioSource` vào field **Audio Source**
   - Kéo sound clip vào field **Click Sound**

---

## 🎨 CÁC LOẠI ANIMATION

### 1. Scale Animation (Mặc định)
- **Hiệu ứng**: Button scale down khi click
- **Dùng khi**: Muốn hiệu ứng đơn giản, mượt mà
- **Settings**: 
  - Click Scale: 0.9
  - Animation Duration: 0.2s

### 2. Bounce Animation
- **Hiệu ứng**: Button scale down → bounce back với overshoot
- **Dùng khi**: Muốn hiệu ứng vui nhộn, nổi bật
- **Settings**:
  - Click Scale: 0.9
  - Animation Duration: 0.3s

### 3. Shake Animation
- **Hiệu ứng**: Button rung lắc khi click
- **Dùng khi**: Muốn hiệu ứng mạnh mẽ, thu hút
- **Settings**:
  - Animation Duration: 0.2s

### 4. Pulse Animation
- **Hiệu ứng**: Button scale up → scale down → về bình thường
- **Dùng khi**: Muốn hiệu ứng nhấp nháy
- **Settings**:
  - Hover Scale: 1.1
  - Click Scale: 0.9
  - Animation Duration: 0.3s

---

## 📝 VÍ DỤ HOÀN CHỈNH

### Setup Main Menu với AnimatedButton

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Animated Buttons")]
    [SerializeField] private AnimatedButton buttonNewMap;
    [SerializeField] private AnimatedButton buttonLoadMap;
    [SerializeField] private AnimatedButton buttonExit;
    
    [Header("Settings")]
    [SerializeField] private string playSceneName = "PlayScene";

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        // New Map Button - Bounce animation
        if (buttonNewMap != null)
        {
            buttonNewMap.SetOnClickAction(OnNewMapClicked);
            // Có thể set animation type từ code nếu cần:
            // buttonNewMap.animationType = AnimatedButton.AnimationType.Bounce;
        }
        
        // Load Map Button - Scale animation
        if (buttonLoadMap != null)
        {
            buttonLoadMap.SetOnClickAction(OnLoadMapClicked);
        }
        
        // Exit Button - Shake animation
        if (buttonExit != null)
        {
            buttonExit.SetOnClickAction(OnExitClicked);
            // buttonExit.animationType = AnimatedButton.AnimationType.Shake;
        }
    }

    private void OnNewMapClicked()
    {
        Debug.Log("[MainMenu] New Map clicked");
        // Reset game data nếu cần
        // ResetGameData();
        SceneManager.LoadScene(playSceneName);
    }

    private void OnLoadMapClicked()
    {
        Debug.Log("[MainMenu] Load Map clicked");
        // Load game đã lưu (sẽ tự động load từ Firebase)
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

### Vấn đề 1: Button không có animation

**Nguyên nhân**:
- Chưa thêm `AnimatedButton` component
- Button bị disable
- EventSystem không có trong scene

**Giải pháp**:
1. Kiểm tra `AnimatedButton` component đã được thêm
2. Kiểm tra Button component có `Interactable` = true
3. Đảm bảo có `EventSystem` trong scene (Unity tự động tạo khi tạo Canvas)

### Vấn đề 2: Action không trigger

**Nguyên nhân**:
- Chưa setup action
- `Wait For Animation` = false nhưng action được gọi quá sớm

**Giải pháp**:
1. Kiểm tra `On Button Clicked` event đã được setup
2. Nếu dùng code, kiểm tra `SetOnClickAction()` đã được gọi
3. Đảm bảo `Wait For Animation` = true nếu muốn đợi animation xong

### Vấn đề 3: Animation bị giật/lag

**Nguyên nhân**:
- Animation duration quá ngắn
- Frame rate thấp

**Giải pháp**:
1. Tăng `Animation Duration` lên 0.3-0.5s
2. Tối ưu game performance

### Vấn đề 4: Sound không phát

**Nguyên nhân**:
- Chưa gán AudioSource
- Chưa gán AudioClip
- AudioSource bị mute

**Giải pháp**:
1. Kiểm tra `Audio Source` đã được gán
2. Kiểm tra `Click Sound` đã được gán
3. Kiểm tra AudioSource không bị mute

---

## 💡 TIPS & BEST PRACTICES

1. **Animation Duration**:
   - Ngắn (0.1-0.2s): Responsive, nhanh
   - Vừa (0.2-0.3s): Cân bằng, mượt mà (khuyên dùng)
   - Dài (0.3-0.5s): Nổi bật, nhưng có thể chậm

2. **Animation Type**:
   - **Scale**: Dùng cho hầu hết buttons (mặc định)
   - **Bounce**: Dùng cho buttons quan trọng (New Game, Start)
   - **Shake**: Dùng cho buttons đặc biệt (Exit, Delete)
   - **Pulse**: Dùng cho buttons cần thu hút (Special offers)

3. **Hover vs Click**:
   - Hover: Scale up nhẹ (1.05-1.1) để feedback
   - Click: Scale down (0.85-0.9) để cảm giác "nhấn"

4. **Sound Effects**:
   - Dùng sound ngắn (< 0.5s)
   - Volume vừa phải (0.3-0.5)
   - Có thể dùng cùng 1 sound cho tất cả buttons

---

## ✅ CHECKLIST

### Setup AnimatedButton:
- [ ] Thêm `AnimatedButton` component vào button
- [ ] Cấu hình animation type
- [ ] Setup action (UnityEvent hoặc code)
- [ ] Test animation hoạt động
- [ ] Test action trigger đúng

### Optional:
- [ ] Thêm sound effect
- [ ] Tùy chỉnh animation duration
- [ ] Tùy chỉnh scale values
- [ ] Test trên nhiều resolutions

---

## 🎯 KẾT QUẢ

Sau khi setup, button sẽ:
- ✅ Có animation mượt mà khi click
- ✅ Có hover effect
- ✅ Trigger action sau animation
- ✅ Có sound effect (nếu setup)
- ✅ Tránh double click

**Chúc bạn thành công!** 🎮✨


