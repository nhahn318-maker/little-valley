# Hướng Dẫn Setup Map Warp System
## Hệ thống warp giữa các maps trong cùng scene

---

## 📋 MỤC LỤC

1. [Tổng Quan](#tổng-quan)
2. [Cấu Trúc Hệ Thống](#cấu-trúc-hệ-thống)
3. [Setup LocationManager](#setup-locationmanager)
4. [Setup WarpManager](#setup-warpmanager)
5. [Tạo Warp Points](#tạo-warp-points)
6. [Tạo Spawn Anchors](#tạo-spawn-anchors)
7. [Ví Dụ Setup 3 Maps](#ví-dụ-setup-3-maps)
8. [Troubleshooting](#troubleshooting)

---

## 🎯 TỔNG QUAN

Hệ thống warp cho phép player di chuyển giữa các maps trong cùng scene:
- **LocationManager**: Quản lý nhiều maps bằng cách bật/tắt GameObject root
- **WarpManager**: Xử lý warp với fade effect và camera bounds
- **MapWarpPoint**: Điểm warp trong map hiện tại
- **WarpSpawnAnchor**: Điểm spawn trong map đích

### Luồng hoạt động:
```
Player đi vào MapWarpPoint 
  → WarpManager fade out
  → LocationManager bật map đích, tắt map hiện tại
  → Tìm WarpSpawnAnchor với ID tương ứng
  → Spawn player ở vị trí anchor
  → Update camera bounds
  → Fade in
```

---

## 🏗️ CẤU TRÚC HỆ THỐNG

### LocationManager
- Quản lý danh sách locations (maps)
- Mỗi location là một GameObject root chứa toàn bộ map
- Chỉ bật 1 location tại một thời điểm (hoặc nhiều hơn nếu cần)

### WarpManager
- Xử lý việc warp giữa locations
- Fade in/out effect
- Đặt player vào đúng vị trí
- Cập nhật camera bounds

### MapWarpPoint
- Script đặt ở vị trí warp
- Trigger khi player đi vào
- Có thể tự động warp hoặc cần nhấn phím

### WarpSpawnAnchor
- Điểm spawn trong map đích
- Đặt ở vị trí muốn player xuất hiện

---

## 🛠️ SETUP LOCATIONMANAGER

### Bước 1: Tạo GameObject LocationManager

1. Trong scene, tạo GameObject mới:
   - Right-click Hierarchy → `Create Empty`
   - Đặt tên: `LocationManager`

2. Thêm component `LocationManager`:
   - Select `LocationManager`
   - `Add Component` → `Location Manager`

### Bước 2: Tổ chức Maps trong Hierarchy

Cấu trúc Hierarchy gợi ý:
```
Scene Root
├── LocationManager
├── WarpManager
├── Player
├── Main Camera
├── Maps (Parent - có thể để trống hoặc dùng để nhóm)
    ├── FarmMap (GameObject root của map Farm)
    │   ├── Tilemaps
    │   ├── Objects
    │   ├── NPCs
    │   └── ...
    ├── VillageMap (GameObject root của map Village)
    │   ├── Tilemaps
    │   ├── Objects
    │   ├── NPCs
    │   └── ...
    └── ForestMap (GameObject root của map Forest)
        ├── Tilemaps
        ├── Objects
        ├── NPCs
        └── ...
```

### Bước 3: Setup Locations trong LocationManager

1. Select `LocationManager`
2. Trong Inspector, tìm `Locations` array
3. Set `Size` = số lượng maps (ví dụ: 3)
4. Với mỗi location:
   - **Element X**:
     - `Id`: Tên ID của location (ví dụ: `Farm`, `Village`, `Forest`)
     - `Root`: Kéo GameObject root của map tương ứng vào đây

Ví dụ:
- Element 0: `Id = "Farm"`, `Root = FarmMap`
- Element 1: `Id = "Village"`, `Root = VillageMap`
- Element 2: `Id = "Forest"`, `Root = ForestMap`

5. Set `Current Id` = ID của map mặc định khi bắt đầu game (ví dụ: `Farm`)

### Bước 4: Setup Active/Inactive Maps

- **Map mặc định**: Để `Active` = true trong Hierarchy
- **Các maps khác**: Để `Active` = false trong Hierarchy
- LocationManager sẽ tự động quản lý việc bật/tắt khi warp

---

## 🚪 SETUP WARPMANAGER

### Bước 1: Tạo GameObject WarpManager

1. Tạo GameObject mới:
   - Right-click Hierarchy → `Create Empty`
   - Đặt tên: `WarpManager`

2. Thêm component `WarpManager`:
   - `Add Component` → `Warp Manager`

### Bước 2: Setup References

Trong Inspector của `WarpManager`:

1. **Loc**: Kéo `LocationManager` GameObject vào đây

2. **Player**: Kéo Player GameObject vào đây

3. **Camera Follow**: Kéo Camera Follow script vào đây (component trên Main Camera)

4. **Fade**: Tạo fade canvas (nếu chưa có):
   - Right-click Hierarchy → `UI → Canvas`
   - Đặt tên: `FadeCanvas`
   - Set `Render Mode` = `Screen Space - Overlay`
   - Set `Sort Order` = 999 (để luôn ở trên cùng)
   - Tạo Image trong Canvas:
     - Right-click `FadeCanvas` → `UI → Image`
     - Đặt tên: `FadeImage`
     - Set `Color` = Black (0, 0, 0, 255)
     - Set `Rect Transform` → Stretch to fill screen (Anchor Presets: Alt + Shift + Click vào stretch)
   - Thêm CanvasGroup component:
     - Select `FadeImage`
     - `Add Component` → `Canvas Group`
     - Set `Alpha` = 0
     - Set `Interactable` = false
     - Set `Blocks Raycasts` = false
   - Kéo `FadeImage` vào field `Fade` của WarpManager

### Bước 3: Cấu hình Settings

- **Fade Time**: `0.15` (thời gian fade)
- **Reenter Block Time**: `0.35` (thời gian khóa warp sau khi warp)

---

## 🎯 TẠO WARP POINTS

### Bước 1: Tạo Warp Point trong Map 1

1. Tạo GameObject mới trong map hiện tại:
   - Right-click trong Hierarchy (có thể đặt trong map root hoặc tạo riêng)
   - `Create Empty`
   - Đặt tên: `WarpToVillage`

2. Đặt vị trí:
   - Di chuyển GameObject đến vị trí muốn đặt warp point (ví dụ: biên phải của map)

3. Thêm Collider2D:
   - Select `WarpToVillage`
   - `Add Component` → `Box Collider 2D`
   - Set `Is Trigger` = true
   - Điều chỉnh `Size` và `Offset` để phù hợp:
     - `Size`: (2, 2) - kích thước trigger
     - `Offset`: (0, 0) - offset từ center

4. Thêm MapWarpPoint component:
   - `Add Component` → `Map Warp Point`

5. Cấu hình MapWarpPoint:
   - **Target Location Id**: `Village` (ID của location đích)
   - **Target Spawn Anchor Id**: `FromFarm` (ID của spawn anchor trong map đích)
   - **Fallback Spawn Position**: (0, 0, 0) - hoặc vị trí cụ thể nếu không có anchor
   - **Press To Use**: `false` (tự động warp khi bước vào - mặc định)
   - **Warp Key**: `E` (không cần nếu pressToUse = false)
   - **Show Prompt**: `false` (không cần prompt khi tự động warp)
   - **Prompt Text**: (không cần nếu showPrompt = false)
   - **Keep Current Location Active**: `false` (thường là false để chỉ hiển thị 1 map)

6. Tạo UI Prompt (nếu showPrompt = true):
   - Tạo Canvas mới (hoặc dùng Canvas có sẵn):
     - Right-click Hierarchy → `UI → Canvas`
     - Đặt tên: `WarpPromptCanvas`
     - Set `Render Mode` = `Screen Space - Camera`
     - Assign Main Camera vào `Render Camera`
   - Tạo Text:
     - Right-click `WarpPromptCanvas` → `UI → Text - TextMeshPro`
     - Đặt tên: `WarpPromptText`
     - Set text = "Nhấn E để vào Village"
     - Điều chỉnh font size, color
     - Đặt Text ở vị trí trên đầu warp point (có thể dùng World Space Canvas)
   - Kéo `WarpPromptText` vào field `Prompt UI` của MapWarpPoint

### Bước 2: Lặp lại cho các Warp Points khác

Tạo warp points tương tự:
- Map 1 → Map 2
- Map 2 → Map 1
- Map 2 → Map 3
- Map 3 → Map 2
- Map 1 → Map 3
- Map 3 → Map 1

---

## 📍 TẠO SPAWN ANCHORS

### Bước 1: Tạo Spawn Anchor trong Map Đích

1. Tạo GameObject mới trong map đích:
   - Right-click trong Hierarchy (trong map root)
   - `Create Empty`
   - Đặt tên: `SpawnAnchor_FromFarm`

2. Đặt vị trí:
   - Di chuyển GameObject đến vị trí muốn player xuất hiện (ví dụ: biên trái của map)

3. Thêm WarpSpawnAnchor component:
   - `Add Component` → `Warp Spawn Anchor`

4. Cấu hình:
   - **Location Id**: `FromFarm` (phải khớp với `targetSpawnAnchorId` trong MapWarpPoint)

### Bước 2: Lặp lại cho các Spawn Anchors khác

Tạo spawn anchors cho mỗi điểm vào map:
- `FromFarm` - Spawn khi vào từ Farm map
- `FromVillage` - Spawn khi vào từ Village map
- `FromForest` - Spawn khi vào từ Forest map

---

## 📊 VÍ DỤ SETUP 3 MAPS

Giả sử bạn có 3 maps: `Farm`, `Village`, `Forest`

### Map 1: Farm

#### Warp Points:
1. **WarpToVillage**:
   - Vị trí: Biên phải của map
   - Target Location Id: `Village`
   - Target Spawn Anchor Id: `FromFarm`
   - Collider: Box Collider 2D (trigger), Size (2, 2)

2. **WarpToForest**:
   - Vị trí: Biên trên của map
   - Target Location Id: `Forest`
   - Target Spawn Anchor Id: `FromFarm`
   - Collider: Box Collider 2D (trigger), Size (2, 2)

#### Spawn Anchors:
1. **SpawnAnchor_FromVillage**:
   - Vị trí: Biên trái của map
   - Location Id: `FromVillage`

2. **SpawnAnchor_FromForest**:
   - Vị trí: Biên dưới của map
   - Location Id: `FromForest`

### Map 2: Village

#### Warp Points:
1. **WarpToFarm**:
   - Vị trí: Biên trái của map
   - Target Location Id: `Farm`
   - Target Spawn Anchor Id: `FromVillage`

2. **WarpToForest**:
   - Vị trí: Biên trên của map
   - Target Location Id: `Forest`
   - Target Spawn Anchor Id: `FromVillage`

#### Spawn Anchors:
1. **SpawnAnchor_FromFarm**:
   - Vị trí: Biên phải của map
   - Location Id: `FromFarm`

2. **SpawnAnchor_FromForest**:
   - Vị trí: Biên dưới của map
   - Location Id: `FromForest`

### Map 3: Forest

#### Warp Points:
1. **WarpToFarm**:
   - Vị trí: Biên dưới của map
   - Target Location Id: `Farm`
   - Target Spawn Anchor Id: `FromForest`

2. **WarpToVillage**:
   - Vị trí: Biên dưới của map (khác vị trí với WarpToFarm)
   - Target Location Id: `Village`
   - Target Spawn Anchor Id: `FromForest`

#### Spawn Anchors:
1. **SpawnAnchor_FromFarm**:
   - Vị trí: Biên trên của map
   - Location Id: `FromFarm`

2. **SpawnAnchor_FromVillage**:
   - Vị trí: Biên trên của map (khác vị trí với SpawnAnchor_FromFarm)
   - Location Id: `FromVillage`

---

## 🧪 TEST WARP SYSTEM

### Bước 1: Kiểm tra Setup

1. **LocationManager**:
   - [ ] Có trong scene
   - [ ] Tất cả locations đã được add
   - [ ] Current Id đúng

2. **WarpManager**:
   - [ ] Có trong scene
   - [ ] Tất cả references đã được assign
   - [ ] Fade canvas đã setup

3. **Warp Points**:
   - [ ] Có collider trigger
   - [ ] MapWarpPoint component đã add
   - [ ] Target Location Id đúng
   - [ ] Target Spawn Anchor Id đúng

4. **Spawn Anchors**:
   - [ ] Có trong mỗi map
   - [ ] Location Id đúng
   - [ ] Vị trí hợp lý

### Bước 2: Test trong Editor

1. Play game
2. Di chuyển player đến warp point
3. Kiểm tra:
   - Prompt hiển thị đúng không?
   - Nhấn E (hoặc tự động warp) có hoạt động không?
   - Fade effect có mượt không?
   - Map đích có được bật không?
   - Map cũ có được tắt không?
   - Player spawn ở đúng vị trí không?
   - Camera bounds có đúng không?

### Bước 3: Test Warp Ngược Lại

1. Từ map đích, warp về map gốc
2. Kiểm tra player spawn ở đúng vị trí

---

## 🔧 TROUBLESHOOTING

### Vấn đề 1: Player không warp

**Nguyên nhân**:
- WarpManager chưa được setup
- Target location ID sai
- Location chưa được add vào LocationManager

**Giải pháp**:
- Kiểm tra WarpManager có trong scene không
- Kiểm tra target location ID đúng chính xác
- Kiểm tra LocationManager có location đó không

### Vấn đề 2: Player spawn sai vị trí

**Nguyên nhân**:
- Spawn anchor ID không khớp
- Không tìm thấy spawn anchor
- Fallback position sai

**Giải pháp**:
- Kiểm tra `targetSpawnAnchorId` trong MapWarpPoint khớp với `locationId` trong WarpSpawnAnchor
- Đảm bảo WarpSpawnAnchor có trong map đích
- Kiểm tra fallback position

### Vấn đề 3: Camera bounds sai

**Nguyên nhân**:
- CameraFollow chưa được setup
- Không tìm thấy bounds collider hoặc tilemap trong map mới

**Giải pháp**:
- Đảm bảo CameraFollow được assign trong WarpManager
- Kiểm tra map có bounds collider hoặc tilemap không
- Có thể cần thêm CompositeCollider2D hoặc BoxCollider2D cho mỗi map

### Vấn đề 4: Fade effect không hoạt động

**Nguyên nhân**:
- FadeCanvasGroup chưa được setup
- Canvas Group alpha không đúng

**Giải pháp**:
- Tạo FadeCanvasGroup như hướng dẫn
- Đảm bảo Canvas Group được assign
- Kiểm tra alpha ban đầu = 0

### Vấn đề 5: Map không tắt/bật đúng

**Nguyên nhân**:
- Location ID sai
- Location root không đúng

**Giải pháp**:
- Kiểm tra Location ID trong LocationManager khớp với target location ID
- Kiểm tra Location root đúng GameObject

### Vấn đề 6: Warp bị loop (warp liên tục)

**Nguyên nhân**:
- Warp point và spawn anchor quá gần nhau
- Collider trigger quá lớn

**Giải pháp**:
- Đặt warp point và spawn anchor xa nhau hơn
- Giảm kích thước collider trigger
- Kiểm tra `reenterBlockTime` trong WarpManager

---

## ✅ CHECKLIST SETUP

### LocationManager
- [ ] GameObject được tạo
- [ ] Component được add
- [ ] Tất cả locations được add vào array
- [ ] Location IDs đúng
- [ ] Location roots đúng
- [ ] Current Id đúng

### WarpManager
- [ ] GameObject được tạo
- [ ] Component được add
- [ ] LocationManager được assign
- [ ] Player được assign
- [ ] CameraFollow được assign
- [ ] FadeCanvasGroup được assign
- [ ] Settings được cấu hình

### Warp Points (mỗi map)
- [ ] GameObject được tạo
- [ ] Collider2D được add và set trigger
- [ ] MapWarpPoint component được add
- [ ] Target location ID được set đúng
- [ ] Target spawn anchor ID được set đúng
- [ ] Prompt UI được setup (nếu cần)

### Spawn Anchors (mỗi map)
- [ ] GameObject được tạo
- [ ] Vị trí được đặt đúng
- [ ] WarpSpawnAnchor component được add
- [ ] Location ID được set đúng

### Testing
- [ ] Warp từ Map 1 → Map 2 hoạt động
- [ ] Warp từ Map 2 → Map 1 hoạt động
- [ ] Warp từ Map 2 → Map 3 hoạt động
- [ ] Warp từ Map 3 → Map 2 hoạt động
- [ ] Player spawn ở đúng vị trí
- [ ] Camera bounds đúng
- [ ] Fade effect mượt
- [ ] Map cũ được tắt, map mới được bật

---

## 🎯 KẾT LUẬN

Sau khi setup xong, bạn sẽ có hệ thống warp hoàn chỉnh giữa 3 maps trong cùng scene:

1. **Farm** ↔ **Village** ↔ **Forest**
2. Player có thể di chuyển tự do giữa các maps
3. Fade effect mượt mà
4. Player spawn ở đúng vị trí
5. Camera bounds tự động cập nhật
6. Maps được quản lý tự động (bật/tắt)

**Lưu ý quan trọng**:
- Location IDs phải chính xác và nhất quán
- Spawn anchor IDs phải khớp với target spawn anchor IDs
- Đảm bảo mỗi map có bounds collider hoặc tilemap để camera hoạt động đúng
- Chỉ có 1 LocationManager và 1 WarpManager trong scene

**Chúc bạn thành công! 🚀**

