# Hướng dẫn Setup Fishing Minigame

## Tổng quan

Fishing minigame là một trò chơi nhỏ khi player hook được cá. Player phải giữ indicator trong "sweet spot" (vùng màu xanh) để tăng progress bar. Nếu ra ngoài, progress sẽ giảm.

## Cách hoạt động

1. **Sweet Spot**: Vùng màu xanh di chuyển qua lại trên progress bar
2. **Player Indicator**: Vị trí hiện tại của player (điều khiển bằng giữ/thả chuột trái: giữ = di chuyển phải, thả = di chuyển trái)
3. **Progress Bar**: Tăng khi trong sweet spot, giảm khi ra ngoài
4. **Win Condition**: Progress đạt 100%
5. **Lose Condition**: Progress về 0% hoặc hết thời gian (nếu có)

---

## BƯỚC 1: Tạo GameObject cho Minigame

1. Trong Hierarchy, tạo GameObject mới: `FishingMinigame`
2. Add Component: `FishingMinigame` script
3. Cấu hình trong Inspector (giá trị mặc định đã được điều chỉnh để dễ hơn):
   - **Progress Increase Rate**: `0.5` (tốc độ tăng khi trong sweet spot - tăng từ 0.3)
   - **Progress Decrease Rate**: `0.1` (tốc độ giảm khi ngoài sweet spot - giảm từ 0.2, rất chậm)
   - **Sweet Spot Speed**: `0.3` (tốc độ di chuyển sweet spot - chậm hơn, dễ hơn)
   - **Sweet Spot Size**: `0.35` (kích thước sweet spot, 0-1 - lớn hơn, dễ hơn)
   - **Max Time**: `15` (thời gian tối đa - tăng từ 10, 0 = không giới hạn)
   
   **Lưu ý**: Các giá trị mặc định đã được điều chỉnh để minigame dễ hơn. Bạn có thể tùy chỉnh thêm nếu muốn.

---

## BƯỚC 2: Tạo UI Canvas

1. Right-click trong Hierarchy → `UI → Canvas`
2. Đặt tên: `FishingMinigameCanvas`
3. Cấu hình Canvas:
   - **Render Mode**: `Screen Space - Overlay`
   - **Sort Order**: `100` (để hiển thị trên các UI khác)
4. **QUAN TRỌNG**: 
   - **TẮT** Canvas mặc định (uncheck checkbox ở trên cùng của GameObject)
   - Canvas sẽ tự động bật khi minigame bắt đầu
   - Canvas sẽ tự động tắt khi minigame kết thúc

---

## BƯỚC 3: Tạo Minigame Panel

1. Right-click `FishingMinigameCanvas` → `UI → Panel`
2. Đặt tên: `MinigamePanel`
3. Cấu hình Panel:
   - **Anchor**: Center (Alt + Shift để set anchor và position cùng lúc)
   - **Width**: `600`
   - **Height**: `200`
   - **Background Color**: Màu đen với alpha `200` (semi-transparent)

---

## BƯỚC 4: Tạo Progress Bar Container

1. Right-click `MinigamePanel` → `UI → Image`
2. Đặt tên: `ProgressBarContainer`
3. Cấu hình:
   - **Anchor**: Stretch-Stretch (Alt + Shift)
   - **Left/Right/Top/Bottom**: `50` (padding)
   - **Height**: `40`
   - **Source Image**: None (hoặc tạo sprite đơn giản)
   - **Color**: Màu xám đậm (background cho progress bar)

---

## BƯỚC 5: Tạo Progress Bar Fill

1. Right-click `ProgressBarContainer` → `UI → Image`
2. Đặt tên: `ProgressBarFill`
3. Cấu hình:
   - **Anchor**: Left-Stretch (Alt + Shift để set anchor và position cùng lúc)
   - **Left**: `0`
   - **Top**: `0`
   - **Bottom**: `0`
   - **Right**: `0` (để stretch full width và height)
   - **Source Image**: None (hoặc sprite đơn giản)
   - **Color**: Màu xanh lá (hoặc gradient nếu muốn)
   
4. **CÁCH 1 - Dùng Image Type Filled (Nếu có):**
   - Tìm dropdown **Image Type** (ở trên cùng, ngay dưới Source Image)
   - Nếu **KHÔNG THẤY** Image Type dropdown, có thể Unity version của bạn không có hoặc đang bị ẩn
   - Nếu **CÓ** Image Type:
     - Click vào dropdown **Image Type** (mặc định là "Simple")
     - Chọn **"Filled"** từ dropdown
     - Sau khi chọn "Filled", các options sau sẽ xuất hiện:
       - **Fill Method**: Chọn `Horizontal`
       - **Fill Origin**: Chọn `Left`
       - **Fill Amount**: `0` (sẽ được update bởi code)
   
5. **CÁCH 2 - Không dùng Filled (Nếu không có Image Type):**
   - **KHÔNG CẦN** set Image Type = Filled
   - Code sẽ tự động dùng cách khác (thay đổi width) để update progress bar
   - Chỉ cần đảm bảo:
     - Anchor: Left-Stretch
     - Width ban đầu: `0` (hoặc để code tự động set)
     - Color: Màu xanh lá

---

## BƯỚC 6: Tạo Sweet Spot Indicator

1. Right-click `ProgressBarContainer` → `UI → Image`
2. Đặt tên: `SweetSpotIndicator`
3. Cấu hình:
   - **Anchor**: Center
   - **Width**: `120` (20% của 600px container)
   - **Height**: `50` (cao hơn progress bar một chút)
   - **Source Image**: None (hoặc tạo sprite)
   - **Color**: Màu xanh dương với alpha `150` (semi-transparent)
   - **Pivot**: Center (0.5, 0.5)

---

## BƯỚC 7: Tạo Player Indicator

1. Right-click `ProgressBarContainer` → `UI → Image`
2. Đặt tên: `PlayerIndicator`
3. Cấu hình:
   - **Anchor**: Center (Alt + Shift để set anchor và position cùng lúc)
   - **Width**: `20` (có thể tăng lên `40` hoặc `60` để dễ nhìn hơn)
   - **Height**: `60` (cao hơn sweet spot)
   - **Source Image**: None (hoặc tạo sprite mũi tên)
   - **Color**: Màu trắng hoặc vàng
   - **Pivot**: Center (0.5, 0.5) - **QUAN TRỌNG**: Phải là Center để di chuyển mượt
   
   **Lưu ý**: 
   - Nếu tăng Width lên để dễ nhìn, đảm bảo **Pivot** vẫn là **Center (0.5, 0.5)**
   - Code sẽ tự động tính toán vị trí dựa trên center của indicator
   - Nếu indicator di chuyển không mượt, kiểm tra lại Anchor và Pivot

---

## BƯỚC 8: Tạo Progress Text

1. Right-click `MinigamePanel` → `UI → Text - TextMeshPro` (hoặc Text nếu không có TMP)
2. Đặt tên: `ProgressText`
3. Cấu hình:
   - **Anchor**: Top-Center
   - **Position**: Y = `-20`
   - **Font Size**: `24`
   - **Alignment**: Center
   - **Text**: `0%`

---

## BƯỚC 9: Tạo Timer (Optional)

1. Right-click `MinigamePanel` → `UI → Panel`
2. Đặt tên: `TimerPanel`
3. Cấu hình:
   - **Anchor**: Top-Right
   - **Position**: X = `-20`, Y = `-20`
   - **Width**: `80`
   - **Height**: `40`
   - **Background Color**: Màu đen với alpha `200`

4. Right-click `TimerPanel` → `UI → Text - TextMeshPro`
5. Đặt tên: `TimerText`
6. Cấu hình:
   - **Anchor**: Stretch-Stretch
   - **Font Size**: `20`
   - **Alignment**: Center
   - **Text**: `10s`

---

## BƯỚC 10: Kết nối Scripts

1. Chọn GameObject `FishingMinigame`
2. Trong Inspector, kéo `MinigamePanel` vào field **Minigame Panel** của `FishingMinigameUI` script
3. Add Component: `FishingMinigameUI` script vào `FishingMinigame` GameObject
4. Kết nối các references trong `FishingMinigameUI`:
   - **Minigame**: Kéo `FishingMinigame` component vào
   - **Minigame Canvas**: Kéo `FishingMinigameCanvas` GameObject vào (QUAN TRỌNG!)
   - **Minigame Panel**: Kéo `MinigamePanel` vào
   - **Progress Bar Fill**: Kéo `ProgressBarFill` vào
   - **Progress Text**: Kéo `ProgressText` vào
   - **Sweet Spot Indicator**: Kéo `SweetSpotIndicator` vào
   - **Progress Bar Container**: Kéo `ProgressBarContainer` vào
   - **Player Indicator**: Kéo `PlayerIndicator` vào
   - **Timer Text**: Kéo `TimerText` vào (nếu có)
   - **Timer Panel**: Kéo `TimerPanel` vào (nếu có)
   - **Player Indicator Image**: Kéo `PlayerIndicator` Image component vào

---

## BƯỚC 11: Kết nối với PlayerMovement

1. Chọn Player GameObject
2. Trong `PlayerMovement` component:
   - Kéo `FishingMinigame` GameObject vào field **Fishing Minigame**
   - **Fishing Hooked State Name**: `"FishingHooked"` (tên state trong Animator)

---

## BƯỚC 12: Tùy chỉnh UI (Optional)

### Thêm Background Image
- Có thể thêm sprite background cho `MinigamePanel`

### Thêm Instructions Text
- Thêm Text: "Hold Left Mouse Button to move right, release to move left"

### Thêm Visual Effects
- Thêm Particle System khi trong sweet spot
- Thêm animation cho progress bar fill

### Customize Colors
- Sweet Spot: Màu xanh dương
- Player Indicator: Màu vàng/trắng
- Progress Bar Fill: Gradient từ xanh lá → xanh dương

---

## BƯỚC 13: Test

1. Chạy game
2. Cầm Fishing Rod
3. Click vào nước → Casting
4. Chờ icon chấm than → Click để hook
5. Minigame sẽ hiện lên với **progress bar bắt đầu ở 50%** (không thua ngay)
6. Dùng chuột trái: **giữ** để di chuyển player indicator sang phải, **thả** để di chuyển sang trái
7. Giữ trong sweet spot để tăng progress lên 100%
8. Khi đạt 100% → Success!
9. Nếu progress về 0% hoặc hết thời gian → Fail!

---

## Troubleshooting

### Minigame không hiện lên?
- Kiểm tra `FishingMinigame` GameObject có được gán vào `PlayerMovement` không
- Kiểm tra `FishingHookedStateName` có đúng tên state trong Animator không
- Xem Console logs để debug

### UI không cập nhật?
- Kiểm tra tất cả references trong `FishingMinigameUI` đã được gán đúng chưa
- Kiểm tra `Minigame` reference trong `FishingMinigameUI` có trỏ đúng `FishingMinigame` component không

### Sweet Spot không di chuyển?
- Kiểm tra `SweetSpotSpeed` > 0
- Kiểm tra `ProgressBarContainer` reference đã được gán chưa

### Player Indicator không di chuyển?
- Kiểm tra input chuột trái (giữ/thả)
- Kiểm tra `PlayerIndicator` reference đã được gán chưa

### Progress không tăng/giảm?
- Kiểm tra `ProgressIncreaseRate` và `ProgressDecreaseRate` > 0
- Kiểm tra `ProgressBarFill` reference đã được gán chưa

---

## Tùy chỉnh độ khó

**Giá trị mặc định hiện tại đã được điều chỉnh để dễ hơn:**
- `ProgressIncreaseRate`: `0.5` (tăng nhanh)
- `ProgressDecreaseRate`: `0.1` (giảm rất chậm - thất bại chậm hơn)
- `SweetSpotSpeed`: `0.3` (di chuyển chậm)
- `SweetSpotSize`: `0.35` (vùng lớn)
- `MaxTime`: `15` (nhiều thời gian)

### Dễ hơn nữa (nếu vẫn khó):
- Tăng `SweetSpotSize`: `0.4` hoặc `0.5`
- Tăng `ProgressIncreaseRate`: `0.7` hoặc `0.8`
- Giảm `ProgressDecreaseRate`: `0.1` hoặc `0.15`
- Giảm `SweetSpotSpeed`: `0.2` hoặc `0.25`
- Tăng `MaxTime`: `20` hoặc `30`

### Khó hơn (nếu muốn thử thách):
- Giảm `SweetSpotSize`: `0.2` hoặc `0.15`
- Giảm `ProgressIncreaseRate`: `0.3` hoặc `0.2`
- Tăng `ProgressDecreaseRate`: `0.5` hoặc `0.7`
- Tăng `SweetSpotSpeed`: `0.5` hoặc `0.7`
- Giảm `MaxTime`: `10` hoặc `7`

---

## Tiếp theo

Sau khi minigame hoạt động, bạn có thể:
1. Thêm logic thêm fish vào inventory khi success
2. Thêm animation/effects khi win/lose
3. Thêm sound effects
4. Thêm different difficulty levels cho different fish types
5. Thêm rewards system

