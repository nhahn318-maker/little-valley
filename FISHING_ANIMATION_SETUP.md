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

### 3. Roll (Cuộn dây) - Sẽ làm sau:
- `PlayerFishingRollUp`
- `PlayerFishingRollDown`
- `PlayerFishingRollSide`

### 4. Pull (Kéo cần lên) - Sẽ làm sau:
- `PlayerFishingPullUp`
- `PlayerFishingPullDown`
- `PlayerFishingPullSide`

---

## BƯỚC 1: Setup Parameters trong Animator

1. Mở **Animator Controller** của Player
2. Trong tab **Parameters**, thêm:
   - `FishingX` (Float) - Default: 0
   - `FishingY` (Float) - Default: 0

**Lưu ý**: Cả casting và waiting fish sẽ dùng chung 2 parameters này.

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

## BƯỚC 4: Setup Transitions

### 4.1. Transition: Idle → FishingBlend
1. Right-click state **Idle** → `Make Transition` → Click **FishingBlend**
2. Chọn transition (mũi tên) vừa tạo
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck)
   - **Exit Time**: `0`
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (code sẽ play trực tiếp)

### 4.2. Transition: FishingBlend → WaitingFish
1. Right-click state **FishingBlend** → `Make Transition` → Click **WaitingFish**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ✅ (check)
   - **Exit Time**: `1` (chờ animation casting chạy xong 100%)
   - **Transition Duration**: `0.1`
   - **Conditions**: Không cần (tự động chuyển sau khi casting xong)

**Lưu ý quan trọng**: Khi chuyển từ FishingBlend sang WaitingFish, parameters `FishingX` và `FishingY` vẫn giữ nguyên giá trị, nên hướng sẽ được giữ nguyên.

### 4.3. Transition: WaitingFish → Idle
1. Right-click state **WaitingFish** → `Make Transition` → Click **Idle**
2. Chọn transition
3. Trong Inspector:
   - **Has Exit Time**: ❌ (uncheck) - để có thể chuyển ngay khi player di chuyển
   - **Transition Duration**: `0.1`
   - **Conditions**: 
     - Thêm condition: `MoveMagnitude > 0.1` (khi player di chuyển)

---

## BƯỚC 5: Cấu hình Animation Clips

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

## BƯỚC 6: Test

1. Chạy game
2. Cầm Fishing Rod trong toolbar
3. Click vào vùng nước
4. Kiểm tra:
   - Animation casting chạy đúng hướng (Up/Down/Side)
   - Tự động chuyển sang waiting fish với cùng hướng
   - Animation waiting fish loop liên tục
   - Di chuyển player → chuyển về Idle

---

## Giải thích cách hoạt động:

### Khi player click với Fishing Rod:
1. Code tính toán hướng từ `lastMoveDirection`
2. Set `FishingX` và `FishingY`:
   - Up: (0, 1)
   - Down: (0, -1)
   - Side: (1, 0) - Unity sẽ mirror nếu player quay trái
3. Play state "FishingBlend" → Blend tree chọn animation phù hợp
4. Sau khi casting xong → tự động chuyển sang "WaitingFish"
5. "WaitingFish" dùng cùng parameters → giữ nguyên hướng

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

### Animation Side không mirror?
- Kiểm tra animation clip có `Mirror` option trong blend tree
- Hoặc đảm bảo code đã flip player sprite

---

## Tiếp theo (Sau này):

Khi làm Roll và Pull, setup tương tự:
- Tạo blend tree với 3 animations (Up, Down, Side)
- Dùng chung parameters `FishingX` và `FishingY`
- Tạo transitions từ WaitingFish → Roll → Pull → Idle

