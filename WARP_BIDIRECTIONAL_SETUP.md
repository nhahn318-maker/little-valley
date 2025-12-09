# Hướng Dẫn Setup Warp 2 Chiều
## Home ↔ Town ↔ Beach

---

## 📋 TỔNG QUAN

Bạn đã setup được:
- ✅ Home → Town
- ✅ Town → Beach

Bây giờ cần setup ngược lại:
- ⬅️ Beach → Town
- ⬅️ Town → Home

---

## 🔄 CÁCH SETUP WARP NGƯỢC LẠI

### Nguyên tắc:
**Mỗi map cần có:**
1. **MapWarpPoint** - Điểm warp đi (khi player đi vào sẽ warp sang map khác)
2. **WarpSpawnAnchor** - Điểm spawn về (khi player warp từ map khác về sẽ spawn ở đây)

---

## 🏠 MAP 1: HOME

### Đã có (đi ra):
- ✅ **MapWarpPoint** → Town
  - Target Location Id: `Town`
  - Target Spawn Anchor Id: `FromHome`

### Cần thêm (về lại):
- ⬅️ **WarpSpawnAnchor** - Để spawn khi về từ Town
  - Tên: `SpawnAnchor_FromTown`
  - Location Id: `FromTown`
  - Vị trí: Đặt ở vị trí muốn player xuất hiện khi về từ Town (thường là gần điểm warp đi)

**Cách tạo:**
1. Trong Hierarchy, tìm GameObject root của Home map
2. Right-click → `Create Empty`
3. Đặt tên: `SpawnAnchor_FromTown`
4. Di chuyển đến vị trí muốn spawn (ví dụ: gần MapWarpPoint đi Town)
5. `Add Component` → `Warp Spawn Anchor`
6. Trong component:
   - **Location Id**: `FromTown`

---

## 🏘️ MAP 2: TOWN

### Đã có:
- ✅ **MapWarpPoint** → Beach
  - Target Location Id: `Beach`
  - Target Spawn Anchor Id: `FromTown`
- ✅ **WarpSpawnAnchor** - Từ Home về
  - Location Id: `FromHome`

### Cần thêm:
- ⬅️ **MapWarpPoint** - Để về Home
  - Tên: `WarpPoint_ToHome`
  - Target Location Id: `Home`
  - Target Spawn Anchor Id: `FromTown`
  - Vị trí: Đặt ở vị trí muốn warp về Home (thường là đối diện với điểm vào từ Home)

- ⬅️ **WarpSpawnAnchor** - Để spawn khi về từ Beach
  - Tên: `SpawnAnchor_FromBeach`
  - Location Id: `FromBeach`
  - Vị trí: Đặt ở vị trí muốn spawn khi về từ Beach

**Cách tạo MapWarpPoint về Home:**
1. Trong Hierarchy, tìm GameObject root của Town map
2. Right-click → `Create Empty`
3. Đặt tên: `WarpPoint_ToHome`
4. Di chuyển đến vị trí muốn warp (ví dụ: biên trái của map)
5. `Add Component` → `Box Collider 2D`
   - ✅ Is Trigger = true
   - Size: (2, 2) hoặc lớn hơn tùy ý
6. `Add Component` → `Map Warp Point`
7. Trong component:
   - **Target Location Id**: `Home`
   - **Target Spawn Anchor Id**: `FromTown`
   - **Press To Use**: false (tự động warp) hoặc true (cần nhấn phím)

**Cách tạo SpawnAnchor từ Beach:**
1. Trong Hierarchy, tìm GameObject root của Town map
2. Right-click → `Create Empty`
3. Đặt tên: `SpawnAnchor_FromBeach`
4. Di chuyển đến vị trí muốn spawn (ví dụ: biên phải của map)
5. `Add Component` → `Warp Spawn Anchor`
6. Trong component:
   - **Location Id**: `FromBeach`

---

## 🏖️ MAP 3: BEACH

### Đã có:
- ✅ **WarpSpawnAnchor** - Từ Town vào
  - Location Id: `FromTown`

### Cần thêm:
- ⬅️ **MapWarpPoint** - Để về Town
  - Tên: `WarpPoint_ToTown`
  - Target Location Id: `Town`
  - Target Spawn Anchor Id: `FromBeach`
  - Vị trí: Đặt ở vị trí muốn warp về Town (thường là đối diện với điểm vào từ Town)

**Cách tạo:**
1. Trong Hierarchy, tìm GameObject root của Beach map
2. Right-click → `Create Empty`
3. Đặt tên: `WarpPoint_ToTown`
4. Di chuyển đến vị trí muốn warp (ví dụ: biên trái của map)
5. `Add Component` → `Box Collider 2D`
   - ✅ Is Trigger = true
   - Size: (2, 2) hoặc lớn hơn tùy ý
6. `Add Component` → `Map Warp Point`
7. Trong component:
   - **Target Location Id**: `Town`
   - **Target Spawn Anchor Id**: `FromBeach`
   - **Press To Use**: false (tự động warp) hoặc true (cần nhấn phím)

---

## 📊 TÓM TẮT SETUP

### Home Map:
- ✅ MapWarpPoint → Town (đã có)
- ⬅️ SpawnAnchor `FromTown` (cần thêm)

### Town Map:
- ✅ MapWarpPoint → Beach (đã có)
- ✅ SpawnAnchor `FromHome` (đã có)
- ⬅️ MapWarpPoint → Home (cần thêm)
- ⬅️ SpawnAnchor `FromBeach` (cần thêm)

### Beach Map:
- ✅ SpawnAnchor `FromTown` (đã có)
- ⬅️ MapWarpPoint → Town (cần thêm)

---

## ✅ CHECKLIST

### Home Map:
- [ ] Có SpawnAnchor với Location Id = `FromTown`

### Town Map:
- [ ] Có MapWarpPoint với Target Location Id = `Home`, Target Spawn Anchor Id = `FromTown`
- [ ] Có SpawnAnchor với Location Id = `FromBeach`

### Beach Map:
- [ ] Có MapWarpPoint với Target Location Id = `Town`, Target Spawn Anchor Id = `FromBeach`

---

## 🧪 TEST

1. **Test Home → Town → Beach** (đã có)
2. **Test Beach → Town**:
   - Từ Beach, đi vào MapWarpPoint
   - Kiểm tra: Player spawn ở Town tại SpawnAnchor `FromBeach`
3. **Test Town → Home**:
   - Từ Town, đi vào MapWarpPoint về Home
   - Kiểm tra: Player spawn ở Home tại SpawnAnchor `FromTown`

---

## 💡 LƯU Ý QUAN TRỌNG

1. **Location Id phải khớp chính xác** (phân biệt hoa thường):
   - MapWarpPoint `targetSpawnAnchorId` = `FromTown`
   - WarpSpawnAnchor `locationId` = `FromTown` ✅

2. **Vị trí SpawnAnchor**:
   - Nên đặt gần điểm warp đi để player có thể quay lại dễ dàng
   - Hoặc đặt ở vị trí logic (ví dụ: cửa vào nhà)

3. **Collider của MapWarpPoint**:
   - Phải là Trigger
   - Size đủ lớn để player dễ đi vào

4. **Kiểm tra trong LocationManager**:
   - Đảm bảo tất cả locations (`Home`, `Town`, `Beach`) đã được add vào LocationManager

---

## 🔧 TROUBLESHOOTING

### Player không warp về được?
- ✅ Kiểm tra MapWarpPoint có collider trigger không
- ✅ Kiểm tra Target Location Id có đúng không
- ✅ Kiểm tra Target Spawn Anchor Id có khớp với Location Id của SpawnAnchor không
- ✅ Kiểm tra SpawnAnchor có trong map đích không
- ✅ Kiểm tra LocationManager có location đích không

### Player spawn sai vị trí?
- ✅ Kiểm tra vị trí của SpawnAnchor
- ✅ Kiểm tra Fallback Spawn Position trong MapWarpPoint

### Camera không theo player?
- ✅ Kiểm tra camera bounds đã được setup đúng cho map đích chưa
- ✅ Xem Console logs để debug

---

## 📝 VÍ DỤ CỤ THỂ

### Giả sử bạn có:

**Home Map:**
- MapWarpPoint đi Town ở biên phải
- Cần SpawnAnchor `FromTown` ở biên phải (gần MapWarpPoint)

**Town Map:**
- MapWarpPoint đi Beach ở biên phải
- SpawnAnchor `FromHome` ở biên trái
- Cần MapWarpPoint về Home ở biên trái
- Cần SpawnAnchor `FromBeach` ở biên phải

**Beach Map:**
- SpawnAnchor `FromTown` ở biên trái
- Cần MapWarpPoint về Town ở biên trái

---

Chúc bạn setup thành công! 🎮

