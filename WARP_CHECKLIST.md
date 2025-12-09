# Checklist Kiểm Tra Warp Town → Home

## 🔍 KIỂM TRA SETUP

### 1. Kiểm tra LocationManager

**Trong LocationManager:**
- [ ] Có location với ID = `Home` (phân biệt hoa thường)
- [ ] Location `Home` có root GameObject được assign
- [ ] Root GameObject của `Home` đang active trong scene (hoặc sẽ được bật khi warp)

**Cách kiểm tra:**
1. Chọn GameObject có LocationManager component
2. Xem trong Inspector → Locations array
3. Tìm location có ID = `Home`
4. Kiểm tra Root GameObject có được assign không

---

### 2. Kiểm tra SpawnAnchor trong Home Map

**Trong Home Map:**
- [ ] Có GameObject với component `WarpSpawnAnchor`
- [ ] Component `WarpSpawnAnchor` có **Location Id** = `FromTown` (chính xác, phân biệt hoa thường)
- [ ] GameObject chứa SpawnAnchor đang **active** (checkbox ở trên cùng Inspector)
- [ ] SpawnAnchor nằm trong **root GameObject của Home map** (không phải trong Town map)

**Cách kiểm tra:**
1. Tìm GameObject `SpawnAnchorFromTown` (hoặc tên tương tự) trong Hierarchy
2. Kiểm tra nó nằm trong Home map root (không phải Town map)
3. Chọn GameObject → xem Inspector
4. Kiểm tra component `Warp Spawn Anchor`:
   - **Location Id** phải = `FromTown` (không có khoảng trắng thừa, không có ký tự đặc biệt)
5. Kiểm tra checkbox ở trên cùng Inspector phải được bật ✅

---

### 3. Kiểm tra MapWarpPoint trong Town Map

**Trong Town Map:**
- [ ] Có GameObject với component `MapWarpPoint`
- [ ] Component `MapWarpPoint` có:
  - **Target Location Id** = `Home` (chính xác, phân biệt hoa thường)
  - **Target Spawn Anchor Id** = `FromTown` (phải khớp với Location Id của SpawnAnchor trong Home)
- [ ] GameObject có **Box Collider 2D** (hoặc Collider2D khác)
- [ ] Collider có **Is Trigger** = ✅ (checked)
- [ ] Collider có size đủ lớn để player đi vào

**Cách kiểm tra:**
1. Tìm GameObject có MapWarpPoint trong Town map
2. Chọn GameObject → xem Inspector
3. Kiểm tra component `Map Warp Point`:
   - **Target Location Id** = `Home`
   - **Target Spawn Anchor Id** = `FromTown`
4. Kiểm tra component `Box Collider 2D`:
   - ✅ **Is Trigger** phải được check
   - Size phải đủ lớn (ví dụ: 2x2 hoặc lớn hơn)

---

### 4. Kiểm tra Player Tag

**Player GameObject:**
- [ ] Player có Tag = `Player` (chính xác, phân biệt hoa thường)

**Cách kiểm tra:**
1. Chọn Player GameObject
2. Xem Tag ở trên cùng Inspector
3. Phải = `Player`

---

### 5. Kiểm tra WarpManager

**WarpManager:**
- [ ] Có trong scene
- [ ] LocationManager được assign
- [ ] Player Transform được assign
- [ ] CameraFollowPlayer2D được assign

---

## 🐛 DEBUG TRONG CONSOLE

Khi test warp từ Town về Home, mở Console và kiểm tra:

### Logs cần có:

1. **Khi đi vào MapWarpPoint:**
   ```
   [MapWarpPoint] Warping từ 'Town' đến 'Home'
   [MapWarpPoint] Gọi warp với:
   - Target Location: Home
   - Target Spawn Anchor Id: FromTown
   ```

2. **Khi tìm anchor:**
   ```
   [WarpManager] Đang tìm anchor với ID: 'FromTown'
   [WarpManager] Danh sách anchors hiện có: ...
   ```

3. **Nếu tìm thấy anchor:**
   ```
   [WarpManager] ✅ Tìm thấy spawn anchor 'FromTown' tại vị trí: ...
   ```

4. **Nếu KHÔNG tìm thấy anchor:**
   ```
   [WarpManager] ❌ Không tìm thấy spawn anchor 'FromTown'!
   [WarpManager] Có thể anchor chưa được register hoặc Location ID không khớp!
   ```

---

## ✅ CÁC VẤN ĐỀ THƯỜNG GẶP

### Vấn đề 1: Không tìm thấy anchor

**Nguyên nhân:**
- SpawnAnchor không có trong Home map
- Location Id không khớp (`FromTown` vs `fromTown` vs `From Town`)
- SpawnAnchor GameObject bị inactive
- SpawnAnchor không nằm trong root của Home map

**Giải pháp:**
1. Kiểm tra lại Location Id phải khớp chính xác
2. Đảm bảo SpawnAnchor GameObject đang active
3. Đảm bảo SpawnAnchor nằm trong Home map root

---

### Vấn đề 2: Player không warp

**Nguyên nhân:**
- MapWarpPoint collider không phải trigger
- Player không có tag "Player"
- MapWarpPoint bị disable

**Giải pháp:**
1. Kiểm tra Box Collider 2D → Is Trigger = ✅
2. Kiểm tra Player tag = `Player`
3. Kiểm tra MapWarpPoint GameObject đang active

---

### Vấn đề 3: Player spawn sai vị trí

**Nguyên nhân:**
- SpawnAnchor ở sai vị trí
- Fallback position không đúng

**Giải pháp:**
1. Di chuyển SpawnAnchor đến vị trí muốn spawn
2. Hoặc set Fallback Spawn Position trong MapWarpPoint

---

### Vấn đề 4: Location không tồn tại

**Nguyên nhân:**
- LocationManager không có location `Home`
- Location ID không khớp (`Home` vs `home` vs `HOME`)

**Giải pháp:**
1. Kiểm tra LocationManager có location với ID = `Home`
2. Đảm bảo ID khớp chính xác (phân biệt hoa thường)

---

## 📋 CHECKLIST NHANH

Trước khi test, đảm bảo:

- [ ] LocationManager có location `Home`
- [ ] Home map có SpawnAnchor với Location Id = `FromTown`
- [ ] SpawnAnchor GameObject đang active
- [ ] Town map có MapWarpPoint với Target Location Id = `Home`
- [ ] MapWarpPoint có Target Spawn Anchor Id = `FromTown`
- [ ] MapWarpPoint có Box Collider 2D với Is Trigger = ✅
- [ ] Player có Tag = `Player`

---

## 🧪 TEST

1. Play game
2. Đi từ Home → Town (đã hoạt động ✅)
3. Từ Town, đi vào MapWarpPoint về Home
4. Mở Console và xem logs
5. Kiểm tra player có spawn ở đúng vị trí không

---

## 💡 LƯU Ý QUAN TRỌNG

1. **Location Id phải khớp chính xác** (phân biệt hoa thường):
   - MapWarpPoint `targetSpawnAnchorId` = `FromTown`
   - WarpSpawnAnchor `locationId` = `FromTown` ✅

2. **SpawnAnchor phải nằm trong map đích**:
   - SpawnAnchor `FromTown` phải nằm trong **Home map**, không phải Town map

3. **SpawnAnchor GameObject phải active**:
   - Checkbox ở trên cùng Inspector phải được bật ✅

4. **Kiểm tra Console logs**:
   - Logs sẽ cho biết chính xác vấn đề ở đâu

---

Chúc bạn tìm ra vấn đề! 🎮

