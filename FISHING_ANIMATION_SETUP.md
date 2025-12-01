# Hướng dẫn Setup Animation Fishing - Chi tiết

## Tổng quan

Fishing system sử dụng **3 animations** cho mỗi trạng thái:
- **Up**: Hướng lên
- **Down**: Hướng xuống  
- **Side**: Hướng ngang (dùng chung cho Left và Right, Unity sẽ mirror tự động)

## Các Animation cần có:

### 1. Casting (Quăng cần):
- `PlayerFishingCastingUp`
- `PlayerFishingCastingDown`
- `PlayerFishingCastingSide`

### 2. Waiting Fish (Đợi cá):
- `PlayerFishingWaitingUp`
- `PlayerFishingWaitingDown`
- `PlayerFishingWaitingSide`

### 3. Hooked (Cá cắn câu - Kéo cần):
- `PlayerHookedUp`
- `PlayerHookedDown`
- `PlayerHookedSide`

### 4. Captured Fish (Bắt được cá - Thành công):
- `PlayerCapturedFishUp`
- `PlayerCapturedFishDown`
- `PlayerCapturedFishSide`

### 5. Captured No Fish (Không bắt được cá - Thất bại):
- `PlayerCapturedNoFishUp`
- `PlayerCapturedNoFishDown`
- `PlayerCapturedNoFishSide`

### 6. Roll (Cuộn dây) - Sẽ làm sau:
- `PlayerFishingRollUp`
- `PlayerFishingRollDown`
- `PlayerFishingRollSide`

### 7. Pull (Kéo cần lên) - Sẽ làm sau:
- `PlayerFishingPullUp`
- `PlayerFishingPullDown`
- `PlayerFishingPullSide`

---

## BƯỚC 1: Setup Parameters trong Animator

1. Mở **Animator Controller** của Player
2. Trong tab **Parameters**, thêm:
   - `FishingX` (Float) - Default: 0
   - `FishingY` (Float) - Default: 0
   - `FishingHooked` (Trigger) - Dùng để chuyển từ WaitingFish sang FishingHooked
   - `FishingCapturedFish` (Trigger) - Dùng để chuyển từ FishingHooked sang PlayerCapturedFish (khi thành công)
   - `FishingCapturedNoFish` (Trigger) - Dùng để chuyển từ FishingHooked sang PlayerCapturedNoFish (khi thất bại)

**Lưu ý**: Tất cả các blend trees (casting, waiting fish, hooked, captured fish, captured no fish) sẽ dùng chung 2 parameters `FishingX` và `FishingY`.

---

## BƯỚC 2: Tạo Blend Tree cho "FishingBlend" (Casting)

### 2.1. Tạo State "FishingBlend"
1. Right-click vào vùng trống trong Animator → `Create State → Empty`
2. Đổi tên thành `FishingBlend`
3. Chọn state "FishingBlend"

### 2.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở cửa sổ Blend Tree

### 2.3. Cấu hình Blend Tree
1. Trong cửa sổ Blend Tree, setup:
   - **Blend Type**: `2D Simple Directional`
   - **Parameters**: 
     - `FishingX`
     - `FishingY`
   - **Min Threshold**: `0`
   - **Max Threshold**: `1`

### 2.4. Thêm 3 Animations vào Blend Tree

Click nút **+** để thêm motion, thêm 3 motions:

#### Motion 1: Up (Hướng lên)
- **Motion**: Kéo `PlayerFishingCastingUp` vào
- **Threshold**: `0` (Unity tự động)
- **Position**: 
  - X: `0`
  - Y: `1`

#### Motion 2: Down (Hướng xuống)
- **Motion**: Kéo `PlayerFishingCastingDown` vào
- **Threshold**: `0.333` (Unity tự động)
- **Position**: 
  - X: `0`
  - Y: `-1`

#### Motion 3: Side (Hướng ngang - Left/Right)
- **Motion**: Kéo `PlayerFishingCastingSide` vào
- **Threshold**: `0.666` (Unity tự động)
- **Position**: 
  - X: `1`
  - Y: `0`

**Lưu ý**: Animation Side sẽ tự động mirror khi player quay trái (FishingX = -1)

### 2.5. Kiểm tra Blend Tree
- Trong cửa sổ Blend Tree, bạn sẽ thấy 3 điểm:
  - Điểm trên cùng (Up)
  - Điểm dưới cùng (Down)
  - Điểm bên phải (Side)

---

## BƯỚC 3: Tạo Blend Tree cho "WaitingFish"

### 3.1. Tạo State "WaitingFish"
1. Right-click vào vùng trống → `Create State → Empty`
2. Đổi tên thành `WaitingFish`
3. Chọn state "WaitingFish"

### 3.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở

### 3.3. Cấu hình Blend Tree (giống hệt FishingBlend)
1. **Blend Type**: `2D Simple Directional`
2. **Parameters**: `FishingX`, `FishingY`
3. **Min Threshold**: `0`
4. **Max Threshold**: `1`

### 3.4. Thêm 3 Animations vào Blend Tree

#### Motion 1: Up
- **Motion**: `PlayerFishingWaitingUp`
- **Position**: X=0, Y=1

#### Motion 2: Down
- **Motion**: `PlayerFishingWaitingDown`
- **Position**: X=0, Y=-1

#### Motion 3: Side
- **Motion**: `PlayerFishingWaitingSide`
- **Position**: X=1, Y=0

---

## BƯỚC 4: Tạo Blend Tree cho "FishingHooked" (Cá cắn câu)

### 4.1. Tạo State "FishingHooked"
1. Right-click vào vùng trống → `Create State → Empty`
2. Đổi tên thành `FishingHooked`
3. Chọn state "FishingHooked"

### 4.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở

### 4.3. Cấu hình Blend Tree (giống hệt FishingBlend và WaitingFish)
1. **Blend Type**: `2D Simple Directional`
2. **Parameters**: 
   - `FishingX` (dùng chung với FishingBlend và WaitingFish)
   - `FishingY` (dùng chung với FishingBlend và WaitingFish)
3. **Min Threshold**: `0`
4. **Max Threshold**: `1`

**⚠️ QUAN TRỌNG**: Phải dùng **CHUNG** parameters `FishingX` và `FishingY` với FishingBlend và WaitingFish, KHÔNG tạo parameters riêng như `HookX`/`HookY`.

### 4.4. Thêm 3 Animations vào Blend Tree

Click nút **+** để thêm motion, thêm 3 motions:

#### Motion 1: Up (Hướng lên)
- **Motion**: Kéo `PlayerHookedUp` vào
- **Position**: 
  - X: `0`
  - Y: `1`

#### Motion 2: Down (Hướng xuống)
- **Motion**: Kéo `PlayerHookedDown` vào
- **Position**: 
  - X: `0`
  - Y: `-1`

#### Motion 3: Side (Hướng ngang - Left/Right)
- **Motion**: Kéo `PlayerHookedSide` vào
- **Position**: 
  - X: `1`
  - Y: `0`

### 4.5. Kiểm tra Blend Tree
- Trong cửa sổ Blend Tree, bạn sẽ thấy 3 điểm:
  - Điểm trên cùng (Up) - (0, 1)
  - Điểm dưới cùng (Down) - (0, -1)
  - Điểm bên phải (Side) - (1, 0)

---

## BƯỚC 5: Setup Transitions

### 5.1. Transition: Idle → FishingBlend
1. Right-click state **Idle** → `Make Transition` → Click **FishingBlend**
2. Chọn transition (mũi tên) vừa tạo
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck)
   - **Exit Time**: `0`
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (code sẽ play trực tiếp)

### 5.2. Transition: FishingBlend → WaitingFish
1. Right-click state **FishingBlend** → `Make Transition` → Click **WaitingFish**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ✅ (check)
   - **Exit Time**: `1` (chờ animation casting chạy xong 100%)
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (tự động chuyển sau khi casting xong)

**Lưu ý quan trọng**: Khi chuyển từ FishingBlend sang WaitingFish, parameters `FishingX` và `FishingY` vẫn giữ nguyên giá trị, nên hướng sẽ được giữ nguyên.

### 5.3. Transition: WaitingFish → FishingHooked
1. Right-click state **WaitingFish** → `Make Transition` → Click **FishingHooked**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck) - để có thể chuyển ngay khi trigger
   - **Exit Time**: `0`
   - **Transition Duration**: `0` hoặc `0.1` (rất ngắn)
   - **Conditions**: 
     - Thêm condition: `FishingHooked` (Trigger) - Khi trigger được set
   - **⚠️ QUAN TRỌNG**: Transition này phải ở **ĐẦU TIÊN** trong danh sách transitions của WaitingFish (priority cao nhất)
     - Nếu có transition `MoveMagnitude > 0.1` khác, transition `FishingHooked` phải ở trên

**Lưu ý quan trọng**: 
- Khi chuyển từ WaitingFish sang FishingHooked, parameters `FishingX` và `FishingY` **PHẢI** giữ nguyên giá trị
- Code sẽ tự động force set lại `FishingX` và `FishingY` trước và sau transition để đảm bảo blendtree nhận đúng hướng

### 5.4. Transition: FishingHooked → PlayerCapturedFish (Khi thành công)
1. Right-click state **FishingHooked** → `Make Transition` → Click **PlayerCapturedFish**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck) - để có thể chuyển ngay khi trigger
   - **Exit Time**: `0`
   - **Transition Duration**: `0` hoặc `0.1` (rất ngắn)
   - **Conditions**: 
     - Thêm condition: `FishingCapturedFish` (Trigger) - Khi trigger được set
   - **⚠️ QUAN TRỌNG**: Transition này phải ở **ĐẦU TIÊN** trong danh sách transitions của FishingHooked (priority cao nhất)

### 5.5. Transition: FishingHooked → PlayerCapturedNoFish (Khi thất bại)
1. Right-click state **FishingHooked** → `Make Transition` → Click **PlayerCapturedNoFish**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck) - để có thể chuyển ngay khi trigger
   - **Exit Time**: `0`
   - **Transition Duration**: `0` hoặc `0.1` (rất ngắn)
   - **Conditions**: 
     - Thêm condition: `FishingCapturedNoFish` (Trigger) - Khi trigger được set
   - **⚠️ QUAN TRỌNG**: Transition này phải ở **SAU** transition `FishingCapturedFish` (priority thấp hơn)

### 5.6. Transition: PlayerCapturedFish → Idle
1. Right-click state **PlayerCapturedFish** → `Make Transition` → Click **Idle**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ✅ (check) - chờ animation chạy xong
   - **Exit Time**: `1` (chờ animation chạy xong 100%)
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (tự động chuyển sau khi animation xong)

### 5.7. Transition: PlayerCapturedNoFish → Idle
1. Right-click state **PlayerCapturedNoFish** → `Make Transition` → Click **Idle**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ✅ (check) - chờ animation chạy xong
   - **Exit Time**: `1` (chờ animation chạy xong 100%)
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (tự động chuyển sau khi animation xong)

### 5.8. Transition: WaitingFish → Idle
1. Right-click state **WaitingFish** → `Make Transition` → Click **Idle**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck) - để có thể chuyển ngay khi player di chuyển
   - **Transition Duration**: `0.1`
   - **Conditions**: 
     - Thêm condition: `MoveMagnitude > 0.1` (khi player di chuyển)
   - **⚠️ QUAN TRỌNG**: Transition này phải ở **SAU** transition `FishingHooked` (priority thấp hơn)

---

## BƯỚC 6: Tạo Blend Tree cho "PlayerCapturedFish" (Bắt được cá - Thành công)

### 6.1. Tạo State "PlayerCapturedFish"
1. Right-click vào vùng trống → `Create State → Empty`
2. Đổi tên thành `PlayerCapturedFish`
3. Chọn state "PlayerCapturedFish"

### 6.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở

### 6.3. Cấu hình Blend Tree (giống hệt các blend tree khác)
1. **Blend Type**: `2D Simple Directional`
2. **Parameters**: 
   - `FishingX` (dùng chung với tất cả các blend tree khác)
   - `FishingY` (dùng chung với tất cả các blend tree khác)
3. **Min Threshold**: `0`
4. **Max Threshold**: `1`

**⚠️ QUAN TRỌNG**: Phải dùng **CHUNG** parameters `FishingX` và `FishingY` với các blend tree khác.

### 6.4. Thêm 3 Animations vào Blend Tree

Click nút **+** để thêm motion, thêm 3 motions:

#### Motion 1: Up (Hướng lên)
- **Motion**: Kéo `PlayerCapturedFishUp` vào
- **Position**: 
  - X: `0`
  - Y: `1`

#### Motion 2: Down (Hướng xuống)
- **Motion**: Kéo `PlayerCapturedFishDown` vào
- **Position**: 
  - X: `0`
  - Y: `-1`

#### Motion 3: Side (Hướng ngang - Left/Right)
- **Motion**: Kéo `PlayerCapturedFishSide` vào
- **Position**: 
  - X: `1`
  - Y: `0`

---

## BƯỚC 7: Tạo Blend Tree cho "PlayerCapturedNoFish" (Không bắt được cá - Thất bại)

### 7.1. Tạo State "PlayerCapturedNoFish"
1. Right-click vào vùng trống → `Create State → Empty`
2. Đổi tên thành `PlayerCapturedNoFish`
3. Chọn state "PlayerCapturedNoFish"

### 7.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở

### 7.3. Cấu hình Blend Tree (giống hệt các blend tree khác)
1. **Blend Type**: `2D Simple Directional`
2. **Parameters**: 
   - `FishingX` (dùng chung với tất cả các blend tree khác)
   - `FishingY` (dùng chung với tất cả các blend tree khác)
3. **Min Threshold**: `0`
4. **Max Threshold**: `1`

**⚠️ QUAN TRỌNG**: Phải dùng **CHUNG** parameters `FishingX` và `FishingY` với các blend tree khác.

### 7.4. Thêm 3 Animations vào Blend Tree

Click nút **+** để thêm motion, thêm 3 motions:

#### Motion 1: Up (Hướng lên)
- **Motion**: Kéo `PlayerCapturedNoFishUp` vào
- **Position**: 
  - X: `0`
  - Y: `1`

#### Motion 2: Down (Hướng xuống)
- **Motion**: Kéo `PlayerCapturedNoFishDown` vào
- **Position**: 
  - X: `0`
  - Y: `-1`

#### Motion 3: Side (Hướng ngang - Left/Right)
- **Motion**: Kéo `PlayerCapturedNoFishSide` vào
- **Position**: 
  - X: `1`
  - Y: `0`

---

## BƯỚC 4: Tạo Blend Tree cho "FishingHooked" (Cá cắn câu)

### 4.1. Tạo State "FishingHooked"
1. Right-click vào vùng trống → `Create State → Empty`
2. Đổi tên thành `FishingHooked`
3. Chọn state "FishingHooked"

### 4.2. Tạo Blend Tree
1. Trong Inspector, click vào field **Motion** (None)
2. Chọn **Create New Blend Tree**
3. Double-click vào Blend Tree để mở

### 4.3. Cấu hình Blend Tree (giống hệt FishingBlend và WaitingFish)
1. **Blend Type**: `2D Simple Directional`
2. **Parameters**: 
   - `FishingX` (dùng chung với FishingBlend và WaitingFish)
   - `FishingY` (dùng chung với FishingBlend và WaitingFish)
3. **Min Threshold**: `0`
4. **Max Threshold**: `1`

**⚠️ QUAN TRỌNG**: Phải dùng **CHUNG** parameters `FishingX` và `FishingY` với FishingBlend và WaitingFish, KHÔNG tạo parameters riêng như `HookX`/`HookY`.

### 4.4. Thêm 3 Animations vào Blend Tree

Click nút **+** để thêm motion, thêm 3 motions:

#### Motion 1: Up (Hướng lên)
- **Motion**: Kéo `PlayerHookedUp` vào
- **Position**: 
  - X: `0`
  - Y: `1`

#### Motion 2: Down (Hướng xuống)
- **Motion**: Kéo `PlayerHookedDown` vào
- **Position**: 
  - X: `0`
  - Y: `-1`

#### Motion 3: Side (Hướng ngang - Left/Right)
- **Motion**: Kéo `PlayerHookedSide` vào
- **Position**: 
  - X: `1`
  - Y: `0`

### 4.5. Kiểm tra Blend Tree
- Trong cửa sổ Blend Tree, bạn sẽ thấy 3 điểm:
  - Điểm trên cùng (Up) - (0, 1)
  - Điểm dưới cùng (Down) - (0, -1)
  - Điểm bên phải (Side) - (1, 0)

---

## BƯỚC 5: Setup Transitions

### 5.1. Transition: Idle → FishingBlend

### 5.1. Enable Loop cho Waiting Animations
1. Mở **Animation** window (Window → Animation → Animation)
2. Chọn Player GameObject
3. Chọn từng animation "waiting":
   - `PlayerFishingWaitingUp`
   - `PlayerFishingWaitingDown`
   - `PlayerFishingWaitingSide`
4. Trong Inspector, check **Loop Time** ✅
5. **Lưu ý**: Animation "casting" KHÔNG nên loop (chỉ chạy 1 lần)

---

---

## BƯỚC 7: Cấu hình Code (PlayerMovement.cs)

Code đã được implement sẵn trong `PlayerMovement.cs`. Bạn chỉ cần kiểm tra các settings trong Inspector:

### 7.1. Settings trong Inspector của PlayerMovement:

1. **Fishing Settings**:
   - `Fishing Blend X Param`: `"FishingX"` (mặc định)
   - `Fishing Blend Y Param`: `"FishingY"` (mặc định)
   - `Fishing Blend State Name`: `"FishingBlend"` (mặc định)
   - `Fishing Waiting State Name`: `"WaitingFish"` (mặc định)

2. **Fishing Bite Settings**:
   - `Fishing Hooked Trigger`: `"FishingHooked"` (mặc định) - Tên trigger trong Animator
   - `Fishing Bite Icon`: Kéo GameObject icon chấm than vào (optional)
   - `Fishing Icon Y Offset`: `1.5` (mặc định) - Vị trí icon trên đầu player

### 7.2. Cách hoạt động của Code:

1. **Khi player click vào nước**:
   - Code tính toán hướng từ player đến vị trí click
   - Set `FishingX` và `FishingY`:
     - Up: (0, 1)
     - Down: (0, -1)
     - Side: (1, 0)
   - Play state "FishingBlend" → Animation casting chạy

2. **Sau khi casting xong**:
   - Tự động chuyển sang "WaitingFish" (giữ nguyên `FishingX` và `FishingY`)
   - Sau 2-5 giây ngẫu nhiên, hiện icon chấm than trên đầu player

3. **Khi player click để hook cá**:
   - Code kiểm tra đang ở state "WaitingFish"
   - **Force set lại** `FishingX` và `FishingY` để đảm bảo giá trị đúng
   - Set trigger `FishingHooked` → Chuyển sang state "FishingHooked"
   - **Force set lại** `FishingX` và `FishingY` sau transition để đảm bảo blendtree nhận đúng hướng

4. **Sau khi animation hooked xong**:
   - Tự động chuyển về "Idle"

### 7.3. Debug Logs:

Code có nhiều debug logs để kiểm tra:
- Giá trị `FishingX` và `FishingY` trước khi trigger
- Xác nhận hướng hợp lệ (Up/Down/Side)
- Giá trị sau transition
- State hiện tại

Xem Console để debug nếu có vấn đề.

---

## BƯỚC 8: Test

1. Chạy game
2. Cầm Fishing Rod trong toolbar
3. Click vào vùng nước
4. Kiểm tra:
   - ✅ Animation casting chạy đúng hướng (Up/Down/Side)
   - ✅ Tự động chuyển sang waiting fish với cùng hướng
   - ✅ Animation waiting fish loop liên tục
   - ✅ Sau 2-5 giây, icon chấm than hiện trên đầu player
   - ✅ Click để hook → Animation hooked chạy **ĐÚNG HƯỚNG** (Up/Down/Side tương ứng với waiting)
   - ✅ Sau khi hooked xong → chuyển về Idle
   - ✅ Di chuyển player trong lúc waiting → chuyển về Idle ngay

---

## Giải thích cách hoạt động:

### Khi player click với Fishing Rod:
1. Code tính toán hướng từ player đến vị trí click
2. Set `FishingX` và `FishingY`:
   - Up: (0, 1)
   - Down: (0, -1)
   - Side: (1, 0) - Unity sẽ mirror nếu player quay trái
3. Play state "FishingBlend" → Blend tree chọn animation phù hợp
4. Sau khi casting xong → tự động chuyển sang "WaitingFish"
5. "WaitingFish" dùng cùng parameters → giữ nguyên hướng
6. Sau 2-5 giây → hiện icon chấm than, chờ player click
7. Khi player click → Set trigger `FishingHooked` → chuyển sang "FishingHooked"
8. Code **force set lại** `FishingX` và `FishingY` để đảm bảo blendtree nhận đúng hướng
9. "FishingHooked" dùng cùng parameters → hiển thị animation đúng hướng
10. Sau khi hooked xong → tự động chuyển về "Idle"

### Vì sao Side dùng chung cho Left/Right?
- Code sẽ flip player sprite khi quay trái (trong `FaceDirectionInstant`)
- Unity Animator có thể mirror animation tự động
- Hoặc animation Side đã được thiết kế để dùng cho cả 2 hướng

---

## Troubleshooting:

### Animation không chuyển đúng hướng?
- Kiểm tra parameters `FishingX` và `FishingY` có được set đúng không
- Kiểm tra vị trí (Position) của các motions trong blend tree

### Waiting fish không giữ hướng?
- Đảm bảo cả 2 blend tree dùng chung parameters `FishingX` và `FishingY`
- Kiểm tra transition không có condition reset parameters

### FishingHooked luôn hiển thị Up thay vì đúng hướng?
- **Nguyên nhân**: Parameters `FishingX` và `FishingY` bị reset về (0, 1) khi transition
- **Giải pháp**:
  1. Đảm bảo transition `WaitingFish → FishingHooked` ở **ĐẦU TIÊN** trong danh sách (priority cao nhất)
  2. Kiểm tra transition không có settings nào reset parameters
  3. Code đã tự động force set lại `FishingX` và `FishingY` trước và sau transition
  4. Xem Console logs để kiểm tra giá trị parameters
  5. Đảm bảo blendtree `FishingHooked` dùng đúng parameters `FishingX` và `FishingY` (không phải HookX/HookY)

### Animation Side không mirror?
- Kiểm tra animation clip có `Mirror` option trong blend tree
- Hoặc đảm bảo code đã flip player sprite

---

## Tiếp theo (Sau này):

Khi làm Roll và Pull, setup tương tự:
- Tạo blend tree với 3 animations (Up, Down, Side)
- Dùng chung parameters `FishingX` và `FishingY`
- Tạo transitions từ WaitingFish → Roll → Pull → Idle

