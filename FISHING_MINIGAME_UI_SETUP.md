# Hướng dẫn Setup UI Fishing Minigame trong Inspector

## Tổng quan

Hướng dẫn này giúp bạn setup đúng các UI elements trong Unity Inspector để đảm bảo `PlayerIndicator` và `SweetSpotIndicator` di chuyển đúng trong phạm vi của `ProgressBarContainer`.

---

## BƯỚC 1: Setup ProgressBarContainer

1. Chọn GameObject `ProgressBarContainer` trong Hierarchy
2. Trong Inspector, tìm component **Rect Transform**
3. Cấu hình **Anchor**:
   - Có thể dùng bất kỳ anchor nào (Stretch, Center, Left, v.v.)
   - Code sẽ tự động tính đúng width và vị trí
4. Đảm bảo có **Width** và **Height** hợp lý (ví dụ: Width = `500`, Height = `40`)

**Lưu ý**: Container có thể có anchor bất kỳ, code sẽ tự động tính đúng.

---

## BƯỚC 2: Setup SweetSpotIndicator

1. Chọn GameObject `SweetSpotIndicator` trong Hierarchy
2. **QUAN TRỌNG**: Đảm bảo `SweetSpotIndicator` là **child** của `ProgressBarContainer`
   - Nếu không, kéo nó vào `ProgressBarContainer` trong Hierarchy

3. Trong Inspector, tìm component **Rect Transform**:
   
   **Anchor Presets:**
   - Click vào icon **Anchor Presets** (ở góc trên bên trái của Rect Transform)
   - Giữ **Alt + Shift** và click vào **Center** (giữa bảng)
   - Hoặc set thủ công:
     - **Anchor Min**: `(0.5, 0.5)`
     - **Anchor Max**: `(0.5, 0.5)`
   
   **Pivot:**
   - **Pivot X**: `0.5`
   - **Pivot Y**: `0.5`
   - (Pivot phải là Center để di chuyển mượt)
   
   **Position:**
   - **Pos X**: `0` (sẽ được code tự động update)
   - **Pos Y**: `0` (hoặc giá trị Y bạn muốn)
   
   **Size:**
   - **Width**: `120` (hoặc kích thước bạn muốn)
   - **Height**: `50` (hoặc kích thước bạn muốn)

4. Trong component **Image**:
   - **Color**: Màu xanh dương với alpha `150` (semi-transparent)
   - **Source Image**: None hoặc sprite bạn muốn

---

## BƯỚC 3: Setup PlayerIndicator

1. Chọn GameObject `PlayerIndicator` trong Hierarchy
2. **QUAN TRỌNG**: Đảm bảo `PlayerIndicator` là **child** của `ProgressBarContainer`
   - Nếu không, kéo nó vào `ProgressBarContainer` trong Hierarchy

3. Trong Inspector, tìm component **Rect Transform**:
   
   **Anchor Presets:**
   - Click vào icon **Anchor Presets** (ở góc trên bên trái của Rect Transform)
   - Giữ **Alt + Shift** và click vào **Center** (giữa bảng)
   - Hoặc set thủ công:
     - **Anchor Min**: `(0.5, 0.5)`
     - **Anchor Max**: `(0.5, 0.5)`
   
   **Pivot:**
   - **Pivot X**: `0.5` ⚠️ **QUAN TRỌNG**: Phải là 0.5!
   - **Pivot Y**: `0.5` ⚠️ **QUAN TRỌNG**: Phải là 0.5!
   - (Pivot phải là Center để di chuyển mượt và đúng vị trí)
   
   **Position:**
   - **Pos X**: `0` (sẽ được code tự động update)
   - **Pos Y**: `0` (hoặc giá trị Y bạn muốn)
   
   **Size:**
   - **Width**: `20-60` (tùy bạn muốn indicator rộng hay hẹp)
   - **Height**: `60` (cao hơn sweet spot để dễ nhìn)

4. Trong component **Image**:
   - **Color**: Màu trắng hoặc vàng (sẽ đổi màu khi trong sweet spot)
   - **Source Image**: None hoặc sprite mũi tên

---

## BƯỚC 4: Setup ProgressBarFill (nếu chưa có)

1. Chọn GameObject `ProgressBarFill` trong Hierarchy
2. Đảm bảo là **child** của `ProgressBarContainer`

3. Trong **Rect Transform**:
   - **Anchor**: Left-Stretch (hoặc Stretch-Stretch)
   - **Left**: `0`
   - **Right**: `0` (nếu dùng stretch)
   - **Top**: `0`
   - **Bottom**: `0`

4. Trong component **Image**:
   - **Image Type**: `Filled` (nếu có) hoặc `Simple`
   - Nếu dùng Filled:
     - **Fill Method**: `Horizontal`
     - **Fill Origin**: `Left`
   - **Color**: Màu xanh lá

---

## BƯỚC 5: Kết nối References trong FishingMinigameUI Script

1. Chọn GameObject có component `FishingMinigameUI` (thường là `FishingMinigame`)
2. Trong Inspector, tìm component `FishingMinigameUI`

3. Kéo các GameObject vào các field tương ứng:
   - **Minigame Panel**: Kéo `MinigamePanel` vào
   - **Minigame Canvas**: Kéo `FishingMinigameCanvas` vào
   - **Progress Bar Fill**: Kéo `ProgressBarFill` Image component vào
   - **Progress Text**: Kéo `ProgressText` TextMeshPro component vào
   - **Sweet Spot Indicator**: Kéo `SweetSpotIndicator` GameObject vào (hoặc RectTransform)
   - **Progress Bar Container**: Kéo `ProgressBarContainer` GameObject vào (hoặc RectTransform)
   - **Player Indicator**: Kéo `PlayerIndicator` GameObject vào (hoặc RectTransform)
   - **Player Indicator Image**: Kéo `PlayerIndicator` Image component vào (để đổi màu)

---

## Checklist Setup

Trước khi test, đảm bảo:

- [ ] `SweetSpotIndicator` là child của `ProgressBarContainer`
- [ ] `PlayerIndicator` là child của `ProgressBarContainer`
- [ ] `SweetSpotIndicator` có **Anchor = Center (0.5, 0.5)**
- [ ] `PlayerIndicator` có **Anchor = Center (0.5, 0.5)**
- [ ] `SweetSpotIndicator` có **Pivot = Center (0.5, 0.5)**
- [ ] `PlayerIndicator` có **Pivot = Center (0.5, 0.5)**
- [ ] Tất cả references trong `FishingMinigameUI` đã được gán
- [ ] `ProgressBarContainer` có width > 0

---

## Troubleshooting

### Indicator không di chuyển hoặc di chuyển sai vị trí?

1. **Kiểm tra Parent**: Đảm bảo indicator là child của `ProgressBarContainer`
   - Trong Hierarchy, indicator phải nằm dưới `ProgressBarContainer`
   - Nếu không, kéo indicator vào `ProgressBarContainer`

2. **Kiểm tra Anchor**: Cả hai indicator phải có Anchor = Center
   - Mở Rect Transform
   - Anchor Min và Max phải là (0.5, 0.5)

3. **Kiểm tra Pivot**: Cả hai indicator phải có Pivot = Center
   - Pivot X và Y phải là 0.5

4. **Kiểm tra References**: Đảm bảo tất cả references đã được gán trong `FishingMinigameUI`

5. **Kiểm tra Console**: Xem có warning nào về parent không đúng không

### Indicator di chuyển ra ngoài container?

- Đảm bảo `ProgressBarContainer` có width hợp lý (không phải 0)
- Kiểm tra lại Anchor và Pivot của indicator
- Đảm bảo indicator là child của container

### Indicator không hiển thị?

- Kiểm tra Image component có được enable không
- Kiểm tra Color alpha > 0
- Kiểm tra GameObject có active không
- Kiểm tra Canvas có active không khi minigame chạy

---

## Lưu ý quan trọng

1. **Anchor và Pivot phải là Center (0.5, 0.5)** cho cả hai indicator
2. **Indicator phải là child của ProgressBarContainer**
3. **Code sẽ tự động tính toán vị trí** dựa trên width của container
4. **Normalized position (0-1)** sẽ được chuyển đổi thành vị trí X trong local space của container
   - 0 = left edge của container
   - 0.5 = center của container
   - 1 = right edge của container

---

## Ví dụ Setup

### ProgressBarContainer
```
Rect Transform:
  Anchor: Stretch-Stretch
  Left: 50
  Right: 50
  Top: 0
  Bottom: 0
  Height: 40
  Width: (tự động tính từ parent)
```

### SweetSpotIndicator
```
Rect Transform:
  Anchor: Center (0.5, 0.5)
  Pivot: Center (0.5, 0.5)
  Pos X: 0 (code sẽ update)
  Pos Y: 0
  Width: 120
  Height: 50
```

### PlayerIndicator
```
Rect Transform:
  Anchor: Center (0.5, 0.5)
  Pivot: Center (0.5, 0.5)
  Pos X: 0 (code sẽ update)
  Pos Y: 0
  Width: 40
  Height: 60
```

---

Sau khi setup xong, chạy game và test minigame. Các indicator sẽ di chuyển đúng trong phạm vi của `ProgressBarContainer`!

