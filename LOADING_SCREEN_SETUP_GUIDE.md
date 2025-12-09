# Hướng Dẫn Setup Loading Screen với Player Animation

## Tổng Quan

Loading Screen này sẽ hiển thị:
- **Background Image**: Hình ảnh farm landscape làm nền
- **Player Animation**: Player chạy animation trên con đường
- **Progress Bar**: Thanh sprite fill di chuyển theo player, hiển thị tiến độ loading

---

## ⚠️ GIẢI QUYẾT NHANH: Canvas Che Player

**Vấn đề**: Canvas UI che mất GameObject LoadingPlayer

**Giải pháp nhanh**:
1. Tạo Canvas mới: `GameObject → UI → Canvas`
2. Đặt tên: `PlayerCanvas`
3. Cấu hình:
   - **Render Mode**: `Screen Space - Camera`
   - **Render Camera**: Kéo `Main Camera` vào
   - **Sorting Order**: `10` (cao hơn Canvas UI = 0)
4. Kéo `LoadingPlayer` vào `PlayerCanvas` (làm child)

Xem chi tiết ở [Bước 2.2](#22-setup-canvas-riêng-cho-player-giải-quyết-canvas-che-player)

---

## BƯỚC 1: Setup Background Image

### 1.1. Tạo Background Image

1. Mở scene `FakeLoading.unity`
2. Right-click trong Hierarchy → `UI → Image`
3. Đặt tên: `BackgroundImage`
4. Cấu hình **Rect Transform**:
   - Click vào icon **Anchor Presets** (góc trên bên trái)
   - Giữ **Alt + Shift** và click vào **Stretch-Stretch** (góc dưới bên phải)
   - Set **Left/Right/Top/Bottom**: `0`
5. Cấu hình **Image Component**:
   - **Source Image**: Kéo hình farm landscape vào đây
   - **Image Type**: `Simple`
   - **Preserve Aspect**: ✅ (nếu muốn giữ tỷ lệ hình ảnh)
   - **Color**: `White` (255, 255, 255, 255)

### 1.2. Điều Chỉnh Background (Tùy chọn)

- Nếu background quá lớn/nhỏ, điều chỉnh **Canvas Scaler**:
  - Chọn `Canvas` trong Hierarchy
  - Trong **Canvas Scaler**:
    - **UI Scale Mode**: `Scale With Screen Size`
    - **Reference Resolution**: `1920 x 1080` (hoặc resolution bạn muốn)

---

## BƯỚC 2: Tạo Player GameObject với Animation

### ⚠️ QUAN TRỌNG: Canvas Che Player

Nếu Canvas che mất LoadingPlayer, có 2 cách giải quyết:

**CÁCH 1 (Khuyến nghị): Tạo Canvas riêng cho Player**
- Tạo Canvas mới với Render Mode = Screen Space - Camera
- Set Sorting Order cao hơn Canvas UI

**CÁCH 2: Đặt Player vào Canvas như UI Element**
- Chuyển Player thành UI element (RectTransform)
- Dễ quản lý nhưng phức tạp hơn về animation

---

### 2.1. Tạo Player GameObject

1. Right-click trong Hierarchy → `Create Empty`
2. Đặt tên: `LoadingPlayer`
3. Thêm components:
   - **Sprite Renderer**: Right-click `LoadingPlayer` → `Component → Rendering → Sprite Renderer`
   - **Animator**: Right-click `LoadingPlayer` → `Component → Miscellaneous → Animator`

### 2.2. Setup Canvas riêng cho Player (Giải quyết Canvas che Player)

**Bước 1: Tạo Canvas mới cho Player**

1. Right-click trong Hierarchy → `UI → Canvas`
2. Đặt tên: `PlayerCanvas`
3. Cấu hình **Canvas** component:
   - **Render Mode**: `Screen Space - Camera`
   - **Render Camera**: Kéo `Main Camera` vào đây
   - **Plane Distance**: `10` (hoặc giá trị phù hợp)
   - **Sorting Order**: `10` (cao hơn Canvas UI mặc định = 0)
   - **Additional Shader Channels**: `None`

**Bước 2: Đặt Player vào PlayerCanvas**

1. Kéo `LoadingPlayer` vào `PlayerCanvas` trong Hierarchy (làm child của PlayerCanvas)
2. **Lưu ý**: Player vẫn dùng Transform (không phải RectTransform), nên vẫn hoạt động bình thường

**Bước 3: Setup Sprite Renderer**

1. Chọn `LoadingPlayer` trong Hierarchy
2. Trong **Sprite Renderer** component:
   - **Sprite**: Kéo player sprite vào đây
   - **Color**: `White` (255, 255, 255, 255)
   - **Sorting Layer**: 
     - Click dropdown **Sorting Layer**
     - Click **Add Sorting Layer...** (nếu chưa có)
     - Thêm layer mới: `LoadingScreen` (hoặc dùng layer có sẵn)
     - Chọn `LoadingScreen` trong dropdown
   - **Order in Layer**: `10`

**Lưu ý**: Với Canvas riêng, Sorting Layer vẫn quan trọng để sắp xếp thứ tự render.

### 2.3. Setup Animator Controller

Bạn có 2 lựa chọn:

**Lựa chọn 1: Dùng Animator Controller có sẵn (`PlayerAnimator.controller`)**
- Đơn giản, nhanh
- Nhưng có thể có nhiều states không cần thiết

**Lựa chọn 2: Dùng Animator Controller mới (`PlayerRunLoadingScreen`) - Khuyến nghị**
- Đơn giản, chỉ có animation run
- Tối ưu hơn cho loading screen

#### 2.3.1. Setup PlayerRunLoadingScreen Controller

**Bước 1: Mở Animator Controller**

1. Trong Project window, tìm và double-click `PlayerRunLoadingScreen.controller`
2. Cửa sổ **Animator** sẽ mở ra

**Bước 2: Tạo Animation State**

1. Right-click vào vùng trống trong Animator window → `Create State → Empty`
2. Đổi tên state thành `Run` (hoặc `Walk`)
3. State này sẽ có màu cam (default state)

**Bước 3: Gán Animation Clip**

1. Chọn state `Run` trong Animator window
2. Trong Inspector, tìm field **Motion** (hiện tại là None)
3. Kéo animation clip vào field **Motion**:
   - Nếu có animation `PlayerWalkSide` hoặc `PlayerRunSide`: Kéo vào
   - Nếu có animation `PlayerWalk` hoặc `PlayerRun`: Kéo vào
   - Nếu chưa có, xem [Bước 2.3.2: Tạo Animation Clip mới](#232-tạo-animation-clip-mới)

**Bước 4: Cấu hình State**

1. Chọn state `Run`
2. Trong Inspector:
   - **Speed**: `1` (tốc độ animation bình thường)
   - **Motion Time**: `0` (bắt đầu từ đầu)
   - **Mirror**: ❌ (không cần mirror)
   - **Cycle Offset**: `0`
   - **Foot IK**: ❌
   - **Write Defaults**: ✅ (nếu Unity version hỗ trợ)

**Bước 5: Set Default State**

1. Right-click state `Run` → `Set as Layer Default State`
2. Hoặc trong Inspector của state, check **Set as Layer Default State**
3. State sẽ chuyển sang màu cam và có mũi tên từ Entry

**Bước 6: Đảm bảo Animation Loop**

1. Chọn animation clip trong Project window (không phải state trong Animator)
2. Trong Inspector:
   - **Loop Time**: ✅ (quan trọng! Animation sẽ lặp lại)
   - **Loop Pose**: ✅ (nếu có)
   - **Cycle Offset**: `0`

**Bước 7: Gán Controller vào Player**

1. Chọn `LoadingPlayer` trong Hierarchy
2. Trong **Animator** component:
   - **Controller**: Kéo `PlayerRunLoadingScreen.controller` vào đây
   - **Avatar**: `None`
   - **Apply Root Motion**: ❌

**Lưu ý**: 
- Với controller đơn giản này, script sẽ tự động play animation `Run` khi Start()
- Không cần set parameters vì chỉ có 1 state duy nhất

#### 2.3.2. Tạo Animation Clip mới (Nếu chưa có)

Nếu bạn chưa có animation clip cho loading screen:

**Cách 1: Dùng Animation có sẵn**

1. Tìm animation `PlayerWalkSide` hoặc `PlayerRunSide` trong Project
2. Duplicate animation: Right-click → `Duplicate`
3. Đổi tên: `PlayerLoadingRun`
4. Kéo vào state `Run` trong Animator Controller

**Cách 2: Tạo Animation mới từ Sprite Sheet**

1. Chọn sprite sheet của player trong Project
2. Trong Inspector, set **Sprite Mode**: `Multiple`
3. Click **Sprite Editor**
4. Slice sprites (tự động hoặc thủ công)
5. Apply và đóng Sprite Editor
6. Tạo Animation:
   - Chọn `LoadingPlayer` trong Hierarchy
   - Window → Animation → Animation (hoặc Ctrl+6)
   - Click **Create** để tạo animation clip mới
   - Đặt tên: `PlayerLoadingRun`
   - Kéo các sprites vào timeline để tạo animation
   - Set **Samples**: `12` (hoặc tùy chỉnh)
   - Đảm bảo **Loop** được bật

**Cách 3: Record Animation từ PlayerAnimator**

1. Mở scene có player đang chạy
2. Chọn player GameObject
3. Window → Animation → Animation
4. Record animation khi player chạy
5. Lưu animation clip
6. Kéo vào `PlayerRunLoadingScreen` controller

#### 2.3.3. Setup với PlayerAnimator Controller (Nếu dùng controller cũ)

Nếu bạn muốn dùng `PlayerAnimator.controller` có sẵn:

1. Chọn `LoadingPlayer` trong Hierarchy
2. Trong **Animator** component:
   - **Controller**: Kéo `PlayerAnimator.controller` vào đây
   - **Avatar**: `None`
   - **Apply Root Motion**: ❌

3. Script sẽ tự động set:
   - `MoveX = 1` (chạy sang phải)
   - `MoveY = 0`
   - `MoveMagnitude = 1` (đang di chuyển)

**Lưu ý**: Controller này có nhiều states phức tạp, nhưng vẫn hoạt động tốt cho loading screen.

### 2.4. Cấu hình Animation trong Script

Sau khi gán Animator Controller vào Player:

1. Chọn `LoadingScreenManager` trong Hierarchy
2. Trong **Loading Screen Manager** component, tìm **Animation Settings**:

**Nếu dùng Controller đơn giản** (như `PlayerRunLoadingScreen`):
   - **Use Simple Controller**: ✅ (check vào)
   - **Run State Name**: `Run` (tên state trong Animator Controller - phải khớp chính xác)

**Nếu dùng Controller phức tạp** (như `PlayerAnimator`):
   - **Use Simple Controller**: ❌ (uncheck)
   - **Run State Name**: Không cần thiết (có thể để trống)

**Lưu ý**: 
- Script sẽ tự động xử lý animation dựa trên loại controller bạn chọn
- Với controller phức tạp, script sẽ tự động set parameters để player chạy sang phải
- Với controller đơn giản, script sẽ play state bạn chỉ định

### 2.5. Đặt Vị Trí Player

1. Chọn `LoadingPlayer` trong Hierarchy
2. Trong **Transform**:
   - **Position X**: `-8` (vị trí bắt đầu con đường - tùy chỉnh theo background)
   - **Position Y**: `-2` (vị trí Y của con đường - tùy chỉnh theo background)
   - **Position Z**: `0`
   - **Rotation**: `(0, 0, 0)`
   - **Scale**: `(1, 1, 1)`

**Lưu ý**: 
- Điều chỉnh X và Y để player đứng đúng trên con đường trong background image
- Với Canvas riêng (Screen Space - Camera), vị trí sẽ được tính theo world space của camera
- Có thể cần điều chỉnh **Plane Distance** trong Canvas để player hiển thị đúng vị trí

### 2.6. Điều Chỉnh Camera (Nếu cần)

Nếu player vẫn bị che hoặc không hiển thị đúng:

1. Chọn `Main Camera` trong Hierarchy
2. Trong **Camera** component:
   - **Projection**: `Orthographic`
   - **Size**: `5` (hoặc giá trị phù hợp với background)
   - **Culling Mask**: Đảm bảo layer của player không bị tắt

3. Kiểm tra **PlayerCanvas**:
   - **Render Camera**: Đảm bảo đã kéo `Main Camera` vào
   - **Plane Distance**: Điều chỉnh nếu player quá gần/xa camera

---

## BƯỚC 3: Tạo Progress Bar trên Con Đường

### 3.1. Tạo Progress Bar Container

1. Right-click `BackgroundImage` trong Hierarchy → `UI → Image`
2. Đặt tên: `ProgressBarContainer`
3. Cấu hình **Rect Transform**:
   - **Anchor Presets**: 
     - Click icon **Anchor Presets**
     - Giữ **Alt + Shift** và click vào **Bottom-Stretch**
   - **Left**: `200` (tùy chỉnh theo vị trí con đường trong background)
   - **Right**: `200` (tùy chỉnh)
   - **Bottom**: `150` (tùy chỉnh theo vị trí con đường)
   - **Height**: `20` (độ dày của progress bar)
4. Cấu hình **Image Component**:
   - **Source Image**: `None` (hoặc tạo sprite đơn giản)
   - **Image Type**: `Simple`
   - **Color**: Màu nâu đất (màu con đường) - ví dụ: `(139, 90, 43, 255)`

### 3.2. Tạo Progress Bar Fill

1. Right-click `ProgressBarContainer` trong Hierarchy → `UI → Image`
2. Đặt tên: `ProgressBarFill`
3. Cấu hình **Rect Transform**:
   - **Anchor Presets**:
     - Click icon **Anchor Presets**
     - Giữ **Alt + Shift** và click vào **Left-Stretch**
   - **Left**: `0`
   - **Top**: `0`
   - **Bottom**: `0`
   - **Right**: `0` (sẽ được code tự động điều chỉnh)
   - **Width**: `0` (ban đầu = 0, sẽ tăng dần)
4. Cấu hình **Image Component**:
   - **Source Image**: `None` (hoặc sprite đơn giản)
   - **Image Type**: `Simple` (hoặc `Filled` nếu muốn dùng fillAmount)
   - **Color**: Màu vàng/cam nổi bật - ví dụ: `(255, 200, 0, 255)`

**Lưu ý**: 
- Nếu dùng **Image Type = Filled**:
  - **Fill Method**: `Horizontal`
  - **Fill Origin**: `Left`
  - **Fill Amount**: `0` (sẽ được code update)
- **Script tự động đồng bộ**: Progress bar sẽ tự động fill theo vị trí thực tế của player trên đường, đảm bảo đồng bộ hoàn toàn

---

## BƯỚC 4: Setup Script LoadingScreenManager

### 4.1. Script đã được tạo sẵn

Script `LoadingScreenManager.cs` đã được tạo sẵn trong `Assets/Assets/Scripts/`

### 4.2. Các tính năng của Script

Script này đã bao gồm:
- ✅ Quản lý vị trí player di chuyển trên con đường
- ✅ Cập nhật progress bar theo tiến độ loading
- ✅ Hỗ trợ cả controller đơn giản và phức tạp
- ✅ Tự động load data từ Firebase
- ✅ Hiển thị phần trăm loading (nếu có text)
- ✅ Xử lý lỗi và timeout
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Image progressBarFill;
    [SerializeField] private RectTransform progressBarContainer;
    
    [Header("Path Settings")]
    [Tooltip("Vị trí X bắt đầu của con đường (bên trái màn hình)")]
    [SerializeField] private float pathStartX = -8f;
    [Tooltip("Vị trí X kết thúc của con đường (bên phải màn hình)")]
    [SerializeField] private float pathEndX = 8f;
    [Tooltip("Vị trí Y của con đường (chiều cao)")]
    [SerializeField] private float pathY = -2f;
    
    [Header("Loading Settings")]
    [Tooltip("Thời gian loading tối thiểu (giây)")]
    [SerializeField] private float minLoadingTime = 2f;
    [Tooltip("Tên scene tiếp theo sau khi loading xong")]
    [SerializeField] private string nextSceneName = "MainMenu";
    
    [Header("Animation Settings")]
    [Tooltip("Tên parameter trong Animator để control animation walk/run")]
    [SerializeField] private string walkAnimationParam = "MoveMagnitude";
    [Tooltip("Tốc độ animation (1 = bình thường, >1 = nhanh hơn)")]
    [SerializeField] private float walkSpeed = 1f;
    
    private float loadingProgress = 0f;
    private bool isLoadingComplete = false;
    
    private void Start()
    {
        InitializePlayer();
        InitializeProgressBar();
        StartCoroutine(LoadGameData());
    }
    
    private void InitializePlayer()
    {
        if (playerTransform == null) return;
        
        // Đặt player ở vị trí bắt đầu
        Vector3 startPos = new Vector3(pathStartX, pathY, 0f);
        playerTransform.position = startPos;
        
        // Đảm bảo player quay mặt sang phải
        Vector3 scale = playerTransform.localScale;
        if (scale.x < 0) scale.x *= -1;
        playerTransform.localScale = scale;
        
        // Bắt đầu animation walk
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat(walkAnimationParam, walkSpeed);
            // Set hướng di chuyển sang phải
            playerAnimator.SetFloat("MoveX", 1f);
            playerAnimator.SetFloat("MoveY", 0f);
        }
    }
    
    private void InitializeProgressBar()
    {
        if (progressBarFill == null) return;
        
        // Reset progress bar về 0
        if (progressBarFill.type == Image.Type.Filled)
        {
            progressBarFill.fillAmount = 0f;
        }
        else
        {
            RectTransform fillRect = progressBarFill.rectTransform;
            fillRect.sizeDelta = new Vector2(0f, fillRect.sizeDelta.y);
        }
    }
    
    private void Update()
    {
        if (!isLoadingComplete)
        {
            UpdatePlayerPosition();
            UpdateProgressBar();
        }
    }
    
    private void UpdatePlayerPosition()
    {
        if (playerTransform == null) return;
        
        // Tính vị trí X dựa trên progress (0 = start, 1 = end)
        float currentX = Mathf.Lerp(pathStartX, pathEndX, loadingProgress);
        Vector3 newPos = new Vector3(currentX, pathY, 0f);
        playerTransform.position = newPos;
    }
    
    private void UpdateProgressBar()
    {
        if (progressBarFill == null || progressBarContainer == null) return;
        
        // Cập nhật progress bar fill
        if (progressBarFill.type == Image.Type.Filled)
        {
            // Dùng fillAmount nếu Image Type = Filled
            progressBarFill.fillAmount = loadingProgress;
        }
        else
        {
            // Tính width dựa trên progress
            float containerWidth = progressBarContainer.rect.width;
            float fillWidth = containerWidth * loadingProgress;
            
            RectTransform fillRect = progressBarFill.rectTransform;
            fillRect.sizeDelta = new Vector2(fillWidth, fillRect.sizeDelta.y);
        }
    }
    
    private IEnumerator LoadGameData()
    {
        float elapsed = 0f;
        loadingProgress = 0f;
        
        // Chờ LoadDataManager load dữ liệu từ Firebase
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        yield return new WaitForSeconds(0.5f); // Chờ thêm một chút để đảm bảo data đã load
        
        // Simulate loading progress
        while (elapsed < minLoadingTime)
        {
            elapsed += Time.deltaTime;
            
            // Tăng progress từ 0 đến 1
            loadingProgress = Mathf.Clamp01(elapsed / minLoadingTime);
            
            yield return null;
        }
        
        // Đảm bảo progress = 1 (100%)
        loadingProgress = 1f;
        isLoadingComplete = true;
        
        // Chờ player đến cuối đường (nếu cần)
        yield return new WaitForSeconds(0.3f);
        
        // Chuyển scene
        SceneManager.LoadScene(nextSceneName);
    }
    
    /// <summary>
    /// Hàm để set next scene từ script khác (nếu cần)
    /// </summary>
    public void SetNextScene(string sceneName)
    {
        nextSceneName = sceneName;
    }
    
    /// <summary>
    /// Hàm để set loading progress thủ công (nếu cần)
    /// </summary>
    public void SetLoadingProgress(float progress)
    {
        loadingProgress = Mathf.Clamp01(progress);
    }
}
```

### 4.2. Lưu Script

- Lưu file script (Ctrl + S)
- Quay lại Unity, script sẽ tự động compile

---

## BƯỚC 5: Setup trong Unity Scene

### 5.1. Tạo GameObject Manager

1. Right-click trong Hierarchy → `Create Empty`
2. Đặt tên: `LoadingScreenManager`
3. Thêm component:
   - Click `Add Component` → Tìm và chọn `Loading Screen Manager`

### 5.2. Kéo References vào Script

1. Chọn `LoadingScreenManager` trong Hierarchy
2. Trong **Loading Screen Manager** component, kéo các GameObject vào:

   **References:**
   - **Player Transform**: Kéo `LoadingPlayer` vào
   - **Player Animator**: Kéo `LoadingPlayer` vào (hoặc component Animator của nó)
   - **Progress Bar Fill**: Kéo `ProgressBarFill` vào
   - **Progress Bar Container**: Kéo `ProgressBarContainer` vào

### 5.3. Điều Chỉnh Path Settings

Trong **Loading Screen Manager** component:

**Path Settings:**
- **Player In Canvas**: 
  - ✅ (checked) = Player nằm trong Canvas (Screen Space - Camera) - **Khuyến nghị**
  - ❌ (unchecked) = Player không nằm trong Canvas (world space)

- **Path Start X**: Vị trí X bắt đầu của con đường
  - **Nếu Player In Canvas = ✅**: Dùng giá trị **Local Position X** (xem trong Inspector khi chọn LoadingPlayer)
  - **Nếu Player In Canvas = ❌**: Dùng giá trị **World Position X**
  - Cách tìm: Chọn `LoadingPlayer` trong Scene view, di chuyển đến đầu đường, xem **Local Position X** (nếu trong Canvas) hoặc **Position X** (nếu không trong Canvas)

- **Path End X**: Vị trí X kết thúc của con đường
  - **Nếu Player In Canvas = ✅**: Dùng giá trị **Local Position X**
  - **Nếu Player In Canvas = ❌**: Dùng giá trị **World Position X**
  - Cách tìm: Di chuyển player đến cuối đường trong Scene view, xem **Local Position X** hoặc **Position X**

- **Path Y**: Vị trí Y của con đường
  - **Nếu Player In Canvas = ✅**: Dùng giá trị **Local Position Y**
  - **Nếu Player In Canvas = ❌**: Dùng giá trị **World Position Y**
  - Cách tìm: Xem giá trị **Local Position Y** hoặc **Position Y** của player trong Scene view

- **Z Position**: Z position của player (chỉ dùng khi Player In Canvas = ✅)
  - Mặc định: `0`
  - **Nếu player không hiển thị**, thử điều chỉnh:
    - `0` (mặc định)
    - `1` hoặc `-1` (di chuyển gần/xa camera hơn)
    - `0.5` hoặc `-0.5` (điều chỉnh nhẹ)
  - Script sẽ dùng giá trị này trực tiếp cho local position Z

**Lưu ý quan trọng**: 
- **Nếu Player In Canvas = ✅**: Script dùng **Local Position** (tương đối với Canvas)
  - Path Start X/End X/Y sẽ được set trực tiếp vào Local Position
  - Giá trị này chính xác với giá trị bạn thấy trong Inspector khi chọn LoadingPlayer
- **Nếu Player In Canvas = ❌**: Script dùng **World Position**
  - Path Start X/End X/Y sẽ được set trực tiếp vào World Position
- **Cách tìm giá trị đúng**: 
  1. Chọn `LoadingPlayer` trong Scene view
  2. Di chuyển player đến vị trí mong muốn
  3. Xem **Local Position** (nếu trong Canvas) hoặc **Position** (nếu không trong Canvas)
  4. Copy giá trị X, Y vào Path Settings

### 5.4. Điều Chỉnh Loading Settings

**Loading Settings:**
- **Min Loading Time**: Thời gian loading tối thiểu (giây)
  - Ví dụ: `2` (2 giây)
  - Nếu muốn loading nhanh hơn: `1.5`
  - Nếu muốn loading chậm hơn: `3`
  - **Lưu ý**: Thời gian thực tế = Min Loading Time / Loading Speed Multiplier

- **Loading Speed Multiplier**: Tốc độ nhân thêm cho cả player và progress bar
  - Mặc định: `1` (tốc độ bình thường)
  - `>1` = Nhanh hơn (ví dụ: `1.5` = nhanh hơn 50%, `2` = nhanh gấp đôi)
  - `<1` = Chậm hơn (ví dụ: `0.8` = chậm hơn 20%, `0.5` = chậm một nửa)
  - **Lưu ý**: Cả player và progress bar sẽ cùng tăng tốc, đảm bảo đồng bộ hoàn toàn

- **Next Scene Name**: Tên scene tiếp theo
  - Ví dụ: `"MainMenu"` hoặc `"PlayScene"`
  - Đảm bảo scene này đã được thêm vào **Build Settings**

### 5.5. Điều Chỉnh Animation Settings

**Animation Settings:**
- **Use Simple Controller**: 
  - ✅ (checked) = Dùng controller đơn giản (chỉ có 1 state Run)
  - ❌ (unchecked) = Dùng controller phức tạp (như PlayerAnimator với nhiều states)

- **Run State Name**: Tên state animation (chỉ dùng khi Use Simple Controller = ✅)
  - Mặc định: `"Run"`
  - Đảm bảo tên này khớp với tên state trong Animator Controller của bạn

---

## BƯỚC 6: Tùy Chỉnh Animation (Tùy chọn)

### 6.1. Sử dụng Animation Có Sẵn

Nếu dùng `PlayerAnimator.controller` (controller phức tạp):
- Set **Use Simple Controller** = ❌
- Script sẽ tự động set parameters `MoveX = 1`, `MoveY = 0`, `MoveMagnitude = 1` để player chạy sang phải
- Đảm bảo Animator có các parameters: `MoveX`, `MoveY`, `MoveMagnitude`

### 6.2. Tạo Animation Riêng cho Loading

Nếu muốn animation đơn giản hơn:

1. Tạo Animation Clip mới:
   - Right-click trong Project → `Create → Animation`
   - Đặt tên: `PlayerLoadingRun`
   - Kéo vào `LoadingPlayer` GameObject
   - Record animation (chạy animation player)

2. Tạo Animator Controller mới:
   - Right-click trong Project → `Create → Animator Controller`
   - Đặt tên: `LoadingPlayerAnimator`
   - Mở Animator window
   - Kéo `PlayerLoadingRun` vào
   - Set làm default state

3. Gán Animator Controller:
   - Chọn `LoadingPlayer`
   - Trong **Animator** component, kéo `LoadingPlayerAnimator` vào **Controller**

4. Cập nhật Script (nếu cần):
   - Trong **Loading Screen Manager** component:
     - **Use Simple Controller**: ✅
     - **Run State Name**: `PlayerLoadingRun` (tên state trong controller)

---

## BƯỚC 7: Tùy Chỉnh Progress Bar (Nâng cao)

### 7.1. Progress Bar Di Chuyển Theo Player

Nếu muốn progress bar fill di chuyển theo vị trí player (thay vì fill từ trái):

**Lưu ý**: Tính năng này chưa được implement trong script hiện tại. Nếu cần, có thể mở rộng script để thêm option này.

Hiện tại script dùng cách fill từ trái sang phải (đơn giản và hiệu quả hơn).

### 7.2. Thêm Text Hiển Thị Phần Trăm

1. Right-click `ProgressBarContainer` → `UI → Text - TextMeshPro`
2. Đặt tên: `LoadingText`
3. Cấu hình:
   - **Anchor**: Center
   - **Position**: `(0, 30)` (phía trên progress bar)
   - **Text**: `"Loading... 0%"`
   - **Font Size**: `24`
   - **Alignment**: Center
   - **Color**: `White`

4. Kéo Text vào Script:
   - Chọn `LoadingScreenManager` trong Hierarchy
   - Trong **Loading Screen Manager** component, kéo `LoadingText` vào field **Loading Text**

**Lưu ý**: Script đã có sẵn tính năng update text, chỉ cần kéo reference vào.

---

## BƯỚC 8: Cải Thiện Visual (Tùy chọn)

### 8.1. Thêm Particle Effects

1. Tạo Particle System:
   - Right-click `LoadingPlayer` → `Effects → Particle System`
   - Đặt tên: `DustParticles`
   - Cấu hình:
     - **Start Lifetime**: `0.5`
     - **Start Speed**: `0.5`
     - **Start Size**: `0.1`
     - **Start Color**: Màu nâu đất
     - **Emission**: `Rate over Time = 10`
     - **Shape**: `Circle`, `Radius = 0.2`

### 8.2. Thêm Sound Effects

1. Tạo Audio Source:
   - Right-click `LoadingScreenManager` → `Audio → Audio Source`
   - Đặt tên: `LoadingAudioSource`
   - Cấu hình:
     - **Audio Clip**: Kéo sound effect footsteps vào
     - **Play On Awake**: ✅
     - **Loop**: ✅

2. Hoặc thêm background music:
   - Tạo Audio Source khác
   - **Audio Clip**: Background music nhẹ nhàng
   - **Volume**: `0.3` (nhẹ nhàng)

### 8.3. Thêm Fade In/Out Effect

**Lưu ý**: Tính năng fade effect chưa được implement trong script hiện tại. Nếu cần, có thể mở rộng script để thêm tính năng này.

Có thể tạo script riêng `FadeTransition.cs` để xử lý fade effect giữa các scene.

---

## BƯỚC 9: Test và Điều Chỉnh

### 9.1. Test Loading Screen

1. Chạy game từ scene `LoginScene` hoặc scene có button chuyển đến `FakeLoading`
2. Quan sát:
   - Player có chạy animation không?
   - Player có di chuyển từ trái sang phải không?
   - Progress bar có fill từ trái sang phải không?
   - Progress bar có di chuyển theo player không? (nếu đã setup)
   - Scene có chuyển đúng không?

### 9.2. Điều Chỉnh Nếu Cần

**Player không hiển thị hoặc không di chuyển:**

1. **Kiểm tra Player In Canvas setting:**
   - Nếu player là child của Canvas → ✅ (checked)
   - Nếu player không trong Canvas → ❌ (unchecked)

2. **Kiểm tra Canvas settings:**
   - Chọn Canvas chứa player (ví dụ: `CanvasPlayer`)
   - **Render Mode**: Phải là `Screen Space - Camera`
   - **Render Camera**: Phải có camera được gán (kéo Main Camera vào)
   - **Plane Distance**: Phải hợp lý (ví dụ: `10`)
   - **Sorting Order**: Phải cao hơn Canvas UI (ví dụ: `10`)

3. **Kiểm tra Camera settings:**
   - Camera phải là **Orthographic**
   - **Size**: Phù hợp với background (ví dụ: `5`)
   - **Culling Mask**: Đảm bảo layer của player không bị tắt

4. **Kiểm tra Player Transform:**
   - Mở Scene view khi đang Play
   - Chọn `LoadingPlayer` và xem **Transform position**
   - Kiểm tra **Scale** không phải (0, 0, 0)
   - Kiểm tra **Sprite Renderer**:
     - **Sprite** phải được gán
     - **Color** alpha phải > 0
     - **Sorting Layer** và **Order in Layer** phải hợp lý

5. **Kiểm tra Path Settings:**
   - **Path Start X**, **Path End X**, **Path Y**:
     - Nếu Player In Canvas = ✅: Dùng giá trị camera space (ví dụ: -8 đến 8)
     - Nếu Player In Canvas = ❌: Dùng giá trị world position
   - Thử giá trị nhỏ hơn: Path Start X = -5, Path End X = 5
   - Hoặc giá trị lớn hơn: Path Start X = -10, Path End X = 10

6. **Debug trong Console:**
   - Script đã tự động log thông tin khi Start
   - Xem Console để biết:
     - Canvas name và Plane Distance
     - Path settings
     - Player position (nếu uncomment debug log trong UpdatePlayerPosition)

7. **Kiểm tra Z Position (QUAN TRỌNG):**
   - Nếu player có thay đổi X nhưng không thấy trên scene → **Vấn đề có thể do Z position**
   - Thử điều chỉnh **Z Offset** trong Path Settings:
     - Bắt đầu với `0`
     - Nếu không thấy, thử `1`, `-1`, `0.5`, `-0.5`
     - Hoặc thử giá trị lớn hơn: `5`, `-5`, `10`, `-10`
   - Kiểm tra trong Scene view khi Play:
     - Chọn `LoadingPlayer`
     - Xem **Transform Position Z**
     - So sánh với camera Z position
     - Player Z phải gần camera Z (trong phạm vi Plane Distance)
   - Kiểm tra Console logs:
     - Script sẽ log position mỗi 60 frames
     - Xem Z position có hợp lý không

8. **Kiểm tra nhanh:**
   - Tạm thời set **Path Start X = 0, Path End X = 0, Path Y = 0, Z Offset = 0**
   - Player sẽ ở giữa màn hình (nếu setup đúng)
   - Nếu vẫn không thấy → thử thay đổi **Z Offset** (1, -1, 5, -5)
   - Nếu vẫn không thấy → kiểm tra Sprite Renderer và Camera

**Progress bar không fill:**
- Kiểm tra **Progress Bar Fill** và **Progress Bar Container** đã được kéo vào script chưa
- Kiểm tra Image Type của Progress Bar Fill

**Animation không chạy:**
- Kiểm tra Animator Controller đã được gán chưa
- Kiểm tra parameter names có đúng không
- Kiểm tra animation có tồn tại trong Animator Controller không

**Loading quá nhanh/chậm:**
- Điều chỉnh **Min Loading Time** trong script

**Scene không chuyển:**
- Kiểm tra **Next Scene Name** có đúng không
- Kiểm tra scene đã được thêm vào **Build Settings** chưa

---

## CHECKLIST

### Setup Cơ Bản
- [ ] Background image đã được set và hiển thị đúng
- [ ] Player GameObject đã được tạo với SpriteRenderer và Animator
- [ ] Player sprite đã được gán
- [ ] Player animation chạy đúng (Walk/Run)
- [ ] Progress bar container và fill đã được setup
- [ ] Progress bar có màu sắc phù hợp

### Script và References
- [ ] LoadingScreenManager script đã được tạo
- [ ] LoadingScreenManager GameObject đã được tạo trong scene
- [ ] Tất cả references đã được kéo vào script:
  - [ ] Player Transform
  - [ ] Player Animator
  - [ ] Progress Bar Fill
  - [ ] Progress Bar Container

### Settings
- [ ] Path settings (Start X, End X, Y) đã đúng với background
- [ ] Loading settings (Min Loading Time, Next Scene Name) đã được set
- [ ] Animation settings (Walk Animation Param, Walk Speed) đã được set

### Test
- [ ] Test loading screen từ scene khác
- [ ] Player di chuyển mượt từ trái sang phải
- [ ] Progress bar fill đúng theo tiến độ
- [ ] Scene chuyển đúng sau khi loading xong

### Tùy Chọn (Nâng cao)
- [ ] Text hiển thị phần trăm đã được thêm
- [ ] Particle effects đã được thêm
- [ ] Sound effects đã được thêm
- [ ] Fade in/out effect đã được thêm

---

## TROUBLESHOOTING

### Vấn Đề: Canvas che mất Player

**Nguyên nhân:**
- Canvas UI (Render Mode = Screen Space - Overlay) luôn render trên cùng, che mất World Space objects

**Giải pháp:**
1. **Tạo Canvas riêng cho Player** (Khuyến nghị):
   - Tạo Canvas mới: `PlayerCanvas`
   - Set **Render Mode** = `Screen Space - Camera`
   - Kéo `Main Camera` vào **Render Camera**
   - Set **Sorting Order** = `10` (cao hơn Canvas UI = 0)
   - Kéo `LoadingPlayer` vào `PlayerCanvas` (làm child)

2. **Hoặc điều chỉnh Canvas UI**:
   - Chọn Canvas UI
   - Set **Sorting Order** = `-10` (thấp hơn PlayerCanvas)
   - Nhưng cách này không khuyến nghị vì có thể ảnh hưởng UI khác

### Vấn Đề: Player không hiển thị

**Nguyên nhân:**
- Sprite chưa được gán vào SpriteRenderer
- Sorting Layer quá thấp, bị background che
- PlayerCanvas chưa được setup đúng
- Camera chưa được gán vào PlayerCanvas

**Giải pháp:**
- Kiểm tra Sprite trong SpriteRenderer component
- Tăng Order in Layer hoặc đổi Sorting Layer
- Kiểm tra PlayerCanvas có Render Camera chưa
- Kiểm tra Sorting Order của PlayerCanvas (phải > Canvas UI)

### Vấn Đề: Player không di chuyển

**Nguyên nhân:**
- Path settings (Start X, End X, Y) không đúng
- Player Transform chưa được kéo vào script

**Giải pháp:**
- Kiểm tra Path settings trong Inspector
- Đảm bảo Player Transform đã được kéo vào script

### Vấn Đề: Progress bar không fill

**Nguyên nhân:**
- Progress Bar Fill hoặc Container chưa được kéo vào script
- Image Type không đúng

**Giải pháp:**
- Kiểm tra references trong script
- Thử đổi Image Type sang Filled hoặc Simple

### Vấn Đề: Animation không chạy

**Nguyên nhân:**
- Animator Controller chưa được gán
- Parameter names không đúng
- Animation không tồn tại trong Animator Controller

**Giải pháp:**
- Kiểm tra Animator Controller trong Animator component
- Kiểm tra parameter names trong Animator window
- Đảm bảo animation Walk/Run có trong Animator Controller

### Vấn Đề: Loading quá nhanh

**Nguyên nhân:**
- Min Loading Time quá nhỏ

**Giải pháp:**
- Tăng Min Loading Time trong script (ví dụ: từ 1 → 2 giây)

### Vấn Đề: Scene không chuyển

**Nguyên nhân:**
- Next Scene Name không đúng
- Scene chưa được thêm vào Build Settings

**Giải pháp:**
- Kiểm tra tên scene trong Build Settings
- Đảm bảo scene đã được thêm vào Build Settings (File → Build Settings)

---

## KẾT LUẬN

Loading Screen này sẽ tạo trải nghiệm loading thú vị và trực quan cho người chơi. Player chạy trên con đường và progress bar fill theo tiến độ loading, giúp người chơi biết được game đang load đến đâu.

**Lưu ý quan trọng:**
- Điều chỉnh Path settings (Start X, End X, Y) để phù hợp với background image của bạn
- Test kỹ để đảm bảo player di chuyển đúng trên con đường
- Có thể tùy chỉnh màu sắc, animation, và effects để phù hợp với style game

Chúc bạn thành công! 🎮✨

