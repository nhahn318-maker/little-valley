# Hướng Dẫn Setup Main Menu
## Tạo Main Menu với Pixel Art Style cho Little Valley

---

## 📋 MỤC LỤC

1. [Tổng Quan](#tổng-quan)
2. [Setup Scene](#setup-scene)
3. [Tạo Background](#tạo-background)
4. [Tạo Title](#tạo-title)
5. [Tạo Buttons](#tạo-buttons)
6. [Scripts & Functionality](#scripts--functionality)
7. [Polish & Animations](#polish--animations)

---

## 🎮 TỔNG QUAN

Main Menu sẽ có:
- **Background**: Sky với clouds, green hills (pixel art style)
- **Title**: "Little Valley" với pixel font
- **3 Buttons chính**: New Map, Load Map, Exit
- **Buttons phụ**: Settings, Social media, etc.

---

## 🎨 SETUP SCENE

### Bước 1: Tạo Main Menu Scene

1. **Tạo Scene mới**:
   - `File → New Scene`
   - Chọn `2D` template
   - Lưu: `Assets/Scenes/MainMenu.unity`

2. **Setup Camera**:
   - Chọn `Main Camera`
   - **Projection**: Orthographic
   - **Size**: 5 (hoặc tùy chỉnh theo kích thước background)
   - **Background**: Màu xanh sky (#87CEEB hoặc tương tự)

3. **Setup Canvas**:
   - `GameObject → UI → Canvas`
   - **Canvas Scaler**:
     - **UI Scale Mode**: Scale With Screen Size
     - **Reference Resolution**: 1920x1080 (hoặc 1280x720)
     - **Match**: 0.5 (width/height)

---

## 🖼️ TẠO BACKGROUND

### Bước 2: Background Layers

Tạo background với nhiều layers để có depth:

#### **Layer 1: Sky Background**
1. Tạo GameObject: `Background_Sky`
2. Thêm `SpriteRenderer`
3. Kéo sprite sky vào (hoặc tạo solid color)
4. **Order in Layer**: -10
5. Scale để cover toàn bộ màn hình

#### **Layer 2: Clouds**
1. Tạo GameObject: `Background_Clouds`
2. Tạo empty GameObject: `Clouds_Container`
3. Tạo nhiều cloud sprites:
   - `Cloud_1`, `Cloud_2`, `Cloud_3`, etc.
4. Đặt ở các vị trí khác nhau
5. **Order in Layer**: -9
6. (Optional) Thêm animation di chuyển chậm

#### **Layer 3: Hills**
1. Tạo GameObject: `Background_Hills`
2. Tạo nhiều hill sprites (foreground, midground):
   - `Hill_Far` (xa, nhạt màu)
   - `Hill_Near` (gần, đậm màu)
3. Đặt từ dưới lên trên
4. **Order in Layer**: -8

#### **Layer 4: Ground (Optional)**
1. Tạo GameObject: `Background_Ground`
2. Sprite ground ở dưới cùng
3. **Order in Layer**: -7

**Cấu trúc Hierarchy**:
```
MainMenu Scene
├── Background_Sky
├── Background_Clouds
│   ├── Cloud_1
│   ├── Cloud_2
│   └── Cloud_3
├── Background_Hills
│   ├── Hill_Far
│   └── Hill_Near
└── Canvas
```

---

## ✨ TẠO TITLE

### Bước 3: Game Title

1. **Tạo Title Text**:
   - `GameObject → UI → Text - TextMeshPro` (hoặc Text nếu không có TMP)
   - Đặt tên: `Title_Main`
   - **Text**: "Little Valley"
   - **Font**: Pixel font (nếu có)
   - **Font Size**: 80-100
   - **Color**: Màu sáng (trắng, vàng, hoặc xanh lá)
   - **Alignment**: Center
   - **Position**: Top-center của màn hình (Y: 200-300)

2. **Thêm Outline/Shadow** (nếu cần):
   - **Outline**: Thêm component `Outline` hoặc `Shadow`
   - **Effect Color**: Đen hoặc màu tối
   - **Effect Distance**: (2, -2)

3. **Thêm Decorative Elements** (optional):
   - Tạo sprites nhỏ: hoa, icon, etc.
   - Đặt xung quanh title
   - Ví dụ: Crown icon trên chữ "I", flower icon, etc.

**Ví dụ Layout**:
```
Title: "Little Valley"
- "Little" (màu xanh nhạt)
- "Valley" (màu xanh lá, lớn hơn)
- Decorative icons xung quanh
```

---

## 🔘 TẠO BUTTONS

### Bước 4: Main Buttons (3 nút chính)

#### **Button 1: New Map**

1. **Tạo Button**:
   - `GameObject → UI → Button - TextMeshPro` (hoặc Button)
   - Đặt tên: `Button_NewMap`
   - **Position**: Center (X: 0, Y: 0)
   - **Size**: (300, 60)

2. **Styling Button**:
   - **Image Component**:
     - **Source Image**: Sprite button (màu nâu nhạt, pixel style)
     - **Image Type**: Sliced (nếu có 9-slice sprite)
   - **Color**: Màu nâu nhạt (#D2B48C hoặc tương tự)

3. **Text trên Button**:
   - Chọn child `Text (TMP)` hoặc `Text`
   - **Text**: "New Map"
   - **Font**: Pixel font
   - **Font Size**: 24-30
   - **Color**: Trắng hoặc đen
   - **Alignment**: Center

4. **Button Component**:
   - **Transition**: Color Tint (hoặc Sprite Swap nếu có)
   - **Normal Color**: (1, 1, 1, 1)
   - **Highlighted Color**: (0.9, 0.9, 0.9, 1)
   - **Pressed Color**: (0.8, 0.8, 0.8, 1)

#### **Button 2: Load Map**

1. Tạo tương tự Button 1:
   - Đặt tên: `Button_LoadMap`
   - **Text**: "Load Map"
   - **Position**: Dưới Button_NewMap (Y: -80)

#### **Button 3: Exit**

1. Tạo tương tự Button 1:
   - Đặt tên: `Button_Exit`
   - **Text**: "Exit"
   - **Position**: Dưới Button_LoadMap (Y: -160)

**Layout Buttons**:
```
Canvas
└── MainMenuPanel
    ├── Button_NewMap
    │   └── Text: "New Map"
    ├── Button_LoadMap
    │   └── Text: "Load Map"
    └── Button_Exit
        └── Text: "Exit"
```

---

### Bước 5: Secondary Buttons (Optional)

#### **Top Right Buttons**

1. **Trophy Button** (Achievements):
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Achievements`
   - **Position**: Top-right (X: 800, Y: 400)
   - **Size**: (50, 50)
   - **Icon**: Trophy sprite

2. **Music Button** (Settings):
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Settings`
   - **Position**: Bên cạnh Trophy (X: 750, Y: 400)
   - **Size**: (50, 50)
   - **Icon**: Music note sprite

3. **Menu Button** (Menu):
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Menu`
   - **Position**: Bên cạnh Settings (X: 700, Y: 400)
   - **Size**: (50, 50)
   - **Icon**: Hamburger menu sprite

#### **Left Side Buttons** (Social Media - Optional)

1. **Play Button** (nếu cần):
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Play`
   - **Position**: Left side
   - **Icon**: Play triangle

2. **Discord Button**:
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Discord`
   - **Position**: Left side, dưới Play
   - **Icon**: Discord logo

3. **Facebook Button**:
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Facebook`
   - **Position**: Left side, dưới Discord
   - **Icon**: Facebook logo

#### **Bottom Right Button**

1. **Exit/Power Button**:
   - `GameObject → UI → Button`
   - Đặt tên: `Button_Power`
   - **Position**: Bottom-right
   - **Size**: (50, 50)
   - **Icon**: Power icon

---

## 💻 SCRIPTS & FUNCTIONALITY

### Bước 6: Main Menu Manager Script

Tạo script quản lý Main Menu:

1. **Tạo Script**:
   - `Assets/Assets/Scripts/UI/MainMenuManager.cs`

2. **Code**:

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button buttonNewMap;
    [SerializeField] private Button buttonLoadMap;
    [SerializeField] private Button buttonExit;
    
    [Header("Optional Buttons")]
    [SerializeField] private Button buttonSettings;
    [SerializeField] private Button buttonAchievements;
    [SerializeField] private Button buttonDiscord;
    [SerializeField] private Button buttonFacebook;
    [SerializeField] private Button buttonPower;

    [Header("Settings")]
    [SerializeField] private string playSceneName = "PlayScene";
    [SerializeField] private string loadingSceneName = "FakeLoading";
    
    // URLs cho social media (optional)
    [Header("Social Media URLs")]
    [SerializeField] private string discordURL = "https://discord.gg/yourlink";
    [SerializeField] private string facebookURL = "https://facebook.com/yourpage";

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        // Main Buttons
        if (buttonNewMap != null)
            buttonNewMap.onClick.AddListener(OnNewMapClicked);
        
        if (buttonLoadMap != null)
            buttonLoadMap.onClick.AddListener(OnLoadMapClicked);
        
        if (buttonExit != null)
            buttonExit.onClick.AddListener(OnExitClicked);

        // Optional Buttons
        if (buttonSettings != null)
            buttonSettings.onClick.AddListener(OnSettingsClicked);
        
        if (buttonAchievements != null)
            buttonAchievements.onClick.AddListener(OnAchievementsClicked);
        
        if (buttonDiscord != null)
            buttonDiscord.onClick.AddListener(OnDiscordClicked);
        
        if (buttonFacebook != null)
            buttonFacebook.onClick.AddListener(OnFacebookClicked);
        
        if (buttonPower != null)
            buttonPower.onClick.AddListener(OnExitClicked);
    }

    private void OnNewMapClicked()
    {
        Debug.Log("[MainMenu] New Map clicked");
        
        // Option 1: Load trực tiếp PlayScene (tạo map mới)
        // SceneManager.LoadScene(playSceneName);
        
        // Option 2: Load qua Loading scene (nếu có)
        SceneManager.LoadScene(loadingSceneName);
        
        // Option 3: Reset game data trước khi load (nếu cần)
        // ResetGameData();
    }

    private void OnLoadMapClicked()
    {
        Debug.Log("[MainMenu] Load Map clicked");
        
        // Load game đã lưu
        // Option 1: Load trực tiếp PlayScene (sẽ tự động load từ Firebase)
        SceneManager.LoadScene(playSceneName);
        
        // Option 2: Load qua Loading scene
        // SceneManager.LoadScene(loadingSceneName);
        
        // Note: Game sẽ tự động load data từ Firebase khi vào PlayScene
        // (dựa vào LoadDataManager và TileMapManager)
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

    private void OnSettingsClicked()
    {
        Debug.Log("[MainMenu] Settings clicked");
        // TODO: Mở Settings panel
        // settingsPanel.SetActive(true);
    }

    private void OnAchievementsClicked()
    {
        Debug.Log("[MainMenu] Achievements clicked");
        // TODO: Mở Achievements panel
        // achievementsPanel.SetActive(true);
    }

    private void OnDiscordClicked()
    {
        Debug.Log("[MainMenu] Discord clicked");
        Application.OpenURL(discordURL);
    }

    private void OnFacebookClicked()
    {
        Debug.Log("[MainMenu] Facebook clicked");
        Application.OpenURL(facebookURL);
    }

    // Optional: Reset game data khi New Map
    private void ResetGameData()
    {
        // Xóa saved data (nếu cần)
        // PlayerPrefs.DeleteAll();
        // Hoặc reset Firebase data (cẩn thận!)
    }
}
```

3. **Gán Script**:
   - Tạo empty GameObject: `MainMenuManager`
   - Thêm component `MainMenuManager`
   - Kéo các buttons vào các fields tương ứng

---

### Bước 7: Setup Scene Transitions

#### **Option 1: Load trực tiếp PlayScene**

```csharp
// Trong OnNewMapClicked() hoặc OnLoadMapClicked()
SceneManager.LoadScene("PlayScene");
```

#### **Option 2: Load qua Loading Scene** (nếu có)

```csharp
// Trong OnNewMapClicked() hoặc OnLoadMapClicked()
SceneManager.LoadScene("FakeLoading");
// FakeLoading scene sẽ tự động load PlayScene sau đó
```

#### **Option 3: Thêm Fade Transition**

Tạo script `SceneTransition.cs`:

```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.5f;

    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(FadeAndLoadScene(sceneName));
    }

    private IEnumerator FadeAndLoadScene(string sceneName)
    {
        // Fade out
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            if (fadeImage != null)
                fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // Load scene
        SceneManager.LoadScene(sceneName);
    }
}
```

---

## 🎨 POLISH & ANIMATIONS

### Bước 8: Thêm Animations

#### **Button Hover Animation**

1. Tạo script `ButtonHoverAnimation.cs`:

```csharp
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Nếu dùng DOTween, hoặc dùng LeanTween

public class ButtonHoverAnimation : MonoBehaviour
{
    private Button button;
    private Vector3 originalScale;
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float animationDuration = 0.2f;

    private void Start()
    {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
    }

    public void OnPointerEnter()
    {
        transform.DOScale(originalScale * hoverScale, animationDuration);
        // Hoặc: LeanTween.scale(gameObject, originalScale * hoverScale, animationDuration);
    }

    public void OnPointerExit()
    {
        transform.DOScale(originalScale, animationDuration);
        // Hoặc: LeanTween.scale(gameObject, originalScale, animationDuration);
    }
}
```

2. Thêm vào buttons:
   - Thêm component `EventTrigger`
   - Add Event: `PointerEnter` → gọi `OnPointerEnter()`
   - Add Event: `PointerExit` → gọi `OnPointerExit()`

#### **Title Animation**

Tạo script `TitleAnimation.cs`:

```csharp
using UnityEngine;
using DG.Tweening;

public class TitleAnimation : MonoBehaviour
{
    [SerializeField] private float bounceHeight = 20f;
    [SerializeField] private float bounceDuration = 2f;

    private void Start()
    {
        // Bounce animation
        transform.DOMoveY(transform.position.y + bounceHeight, bounceDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
```

#### **Cloud Animation**

Tạo script `CloudAnimation.cs`:

```csharp
using UnityEngine;

public class CloudAnimation : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float moveDistance = 10f;

    private Vector3 startPos;
    private float direction = 1f;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position += Vector3.right * moveSpeed * direction * Time.deltaTime;
        
        if (Mathf.Abs(transform.position.x - startPos.x) > moveDistance)
        {
            direction *= -1f;
        }
    }
}
```

---

### Bước 9: Sound Effects

1. **Button Click Sound**:
   - Import sound effect: `button_click.wav`
   - Thêm vào `MainMenuManager`:

```csharp
[Header("Audio")]
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip buttonClickSound;

private void PlayButtonSound()
{
    if (audioSource != null && buttonClickSound != null)
        audioSource.PlayOneShot(buttonClickSound);
}

// Gọi trong mỗi button click:
private void OnNewMapClicked()
{
    PlayButtonSound();
    // ... rest of code
}
```

2. **Background Music**:
   - Import background music: `main_menu_music.mp3`
   - Thêm `AudioSource` component
   - Set `Loop` = true
   - Play on Start

---

## 📝 CHECKLIST SETUP

### Scene Setup:
- [ ] Tạo MainMenu scene
- [ ] Setup Camera (Orthographic)
- [ ] Setup Canvas với Canvas Scaler

### Background:
- [ ] Sky background
- [ ] Clouds (có animation)
- [ ] Hills (foreground, midground)

### Title:
- [ ] Title text "Little Valley"
- [ ] Pixel font
- [ ] Outline/Shadow
- [ ] Decorative elements (optional)

### Buttons:
- [ ] Button_NewMap
- [ ] Button_LoadMap
- [ ] Button_Exit
- [ ] Optional buttons (Settings, Achievements, Social media)

### Scripts:
- [ ] MainMenuManager.cs
- [ ] Gán buttons vào script
- [ ] Test scene transitions

### Polish:
- [ ] Button hover animations
- [ ] Title animation (optional)
- [ ] Cloud animations
- [ ] Sound effects
- [ ] Background music

---

## 🎯 TESTING

### Test Checklist:

1. **Buttons hoạt động**:
   - [ ] Click "New Map" → Load PlayScene
   - [ ] Click "Load Map" → Load PlayScene (với saved data)
   - [ ] Click "Exit" → Quit game

2. **Visual**:
   - [ ] Background hiển thị đúng
   - [ ] Title hiển thị đúng
   - [ ] Buttons có style đẹp
   - [ ] Animations mượt

3. **Responsive**:
   - [ ] UI scale đúng trên các resolution khác nhau
   - [ ] Buttons click được ở mọi vị trí

---

## 🔧 TROUBLESHOOTING

### Vấn đề thường gặp:

1. **Buttons không click được**:
   - Kiểm tra EventSystem có trong scene
   - Kiểm tra Canvas có GraphicRaycaster
   - Kiểm tra buttons có trong Canvas

2. **Scene không load**:
   - Kiểm tra scene name đúng
   - Kiểm tra scene đã được add vào Build Settings
   - Kiểm tra SceneManager.LoadScene() được gọi đúng

3. **UI không hiển thị**:
   - Kiểm tra Canvas Render Mode
   - Kiểm tra Camera reference (nếu dùng Screen Space - Camera)
   - Kiểm tra Canvas Scaler settings

---

## 📚 TÀI LIỆU THAM KHẢO

- Unity UI System: https://docs.unity3d.com/Manual/UISystem.html
- Scene Management: https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager.html
- Button Component: https://docs.unity3d.com/Manual/script-Button.html

---

## ✅ HOÀN THÀNH

Sau khi hoàn thành, bạn sẽ có:
- Main Menu scene đẹp với pixel art style
- 3 buttons chính hoạt động (New Map, Load Map, Exit)
- Smooth transitions giữa scenes
- Animations và sound effects (optional)

**Lưu ý**: Đảm bảo MainMenu scene được add vào Build Settings:
- `File → Build Settings`
- Add `MainMenu.unity` vào Scenes in Build (đặt ở index 0 để load đầu tiên)

Chúc bạn thành công! 🎮✨

