# Hướng Dẫn Setup Grass Đổi Màu Theo Mùa

## Tổng Quan

Grass sẽ tự động đổi màu theo mùa:
- **Xuân**: Grass xanh tươi
- **Hạ**: Grass xanh đậm
- **Thu**: Grass vàng/nâu
- **Đông**: Grass trắng/tuyết

**Không cần tạo Animated Tile** - chỉ cần gán danh sách tiles cho từng mùa.

---

## 🎨 BƯỚC 1: CHUẨN BỊ GRASS TILES

### 1.1. Tạo hoặc Import Grass Tiles cho từng mùa

Bạn cần có grass tiles cho 4 mùa:
- **Spring Grass Tiles**: Grass xanh tươi (mùa mặc định)
- **Summer Grass Tiles**: Grass xanh đậm
- **Fall Grass Tiles**: Grass vàng/nâu
- **Winter Grass Tiles**: Grass trắng/tuyết

**Lưu ý quan trọng:**
- Số lượng tiles trong mỗi mùa phải **GIỐNG NHAU**
- Thứ tự tiles phải **GIỐNG NHAU** (tile index 0 của Spring = tile index 0 của Summer, v.v.)
- Ví dụ: Nếu Spring có 5 tiles, thì Summer/Fall/Winter cũng phải có 5 tiles

### 1.2. Ví dụ cấu trúc:

```
Spring Tiles (5 tiles):
- Grass_Spring_0
- Grass_Spring_1
- Grass_Spring_2
- Grass_Spring_3
- Grass_Spring_4

Summer Tiles (5 tiles):
- Grass_Summer_0  ← Tương ứng với Grass_Spring_0
- Grass_Summer_1  ← Tương ứng với Grass_Spring_1
- Grass_Summer_2  ← Tương ứng với Grass_Spring_2
- Grass_Summer_3  ← Tương ứng với Grass_Spring_3
- Grass_Summer_4  ← Tương ứng với Grass_Spring_4
```

---

## 🔧 BƯỚC 2: SETUP TRONG UNITY

### 2.1. Kiểm tra Asset Type

**"Tileset Grass Summer_55"** có thể là:
- ✅ **Tile** (TileBase) - Có thể kéo trực tiếp
- ❌ **Sprite** - Cần tạo Tile từ Sprite

### 2.2. Tạo Tile từ Sprite (Nếu asset là Sprite)

1. **Right-click Sprite** trong Project window
2. Chọn **Create → Tile → Default Tile** (hoặc **Tile**)
3. Unity sẽ tạo một Tile asset mới
4. **Đặt tên** cho Tile (ví dụ: `Grass_Summer_55_Tile`)
5. **Kéo Tile này** vào field `Grass Tiles Summer`

**Hoặc:**
1. **Right-click trong Project** → `Create → Tile → Default Tile`
2. Chọn Tile vừa tạo
3. Trong Inspector, tìm field **Sprite**
4. **Kéo Sprite** "Tileset Grass Summer_55" vào field Sprite
5. **Kéo Tile này** vào field `Grass Tiles Summer`

---

## 🔧 BƯỚC 3: SETUP TRONG UNITY

### 3.1. Tìm TileMapManager

1. Trong Hierarchy, tìm GameObject có component `TileMapManager`
2. Chọn GameObject đó

### 2.2. Gán Grass Tiles cho từng mùa

Trong Inspector, tìm section **"Grass Tiles by Season"**:

1. **Grass Tiles Spring**:
   - Set **Size** = số lượng grass tiles bạn có (ví dụ: 5)
   - Kéo từng grass tile của mùa Xuân vào:
     - **Element 0**: Grass_Spring_0
     - **Element 1**: Grass_Spring_1
     - **Element 2**: Grass_Spring_2
     - ...

2. **Grass Tiles Summer**:
   - Set **Size** = **GIỐNG** với Spring (ví dụ: 5)
   - Kéo grass tiles của mùa Hạ vào **CÙNG THỨ TỰ**:
     - **Element 0**: Grass_Summer_0 (tương ứng với Spring_0)
     - **Element 1**: Grass_Summer_1 (tương ứng với Spring_1)
     - **Element 2**: Grass_Summer_2 (tương ứng với Spring_2)
     - ...

3. **Grass Tiles Fall**:
   - Set **Size** = **GIỐNG** với Spring
   - Kéo grass tiles của mùa Thu vào **CÙNG THỨ TỰ**

4. **Grass Tiles Winter**:
   - Set **Size** = **GIỐNG** với Spring
   - Kéo grass tiles của mùa Đông vào **CÙNG THỨ TỰ**

---

## ✅ BƯỚC 3: TEST

### 3.1. Test trong Editor

1. **Play game**
2. **Mở Console** để xem logs
3. **Đổi mùa** (nếu có button test hoặc dùng SeasonManager)
4. Kiểm tra grass có đổi màu không

### 3.2. Kiểm tra Logs

Khi đổi mùa, bạn sẽ thấy log:
```
[TileMapManager] Bắt đầu đổi grass tiles cho mùa Winter
[TileMapManager] Đã đổi X grass tiles cho mùa Winter. Không tìm thấy: Y, Null tiles: Z
```

---

## 📋 CẤU TRÚC HIERARCHY

```
TileMapManager (GameObject)
├── TileMapManager (Component)
│   ├── Grass Tiles by Season:
│   │   ├── Grass Tiles Spring (List)
│   │   │   ├── Element 0: Grass_Spring_0
│   │   │   ├── Element 1: Grass_Spring_1
│   │   │   └── ...
│   │   ├── Grass Tiles Summer (List)
│   │   │   ├── Element 0: Grass_Summer_0
│   │   │   ├── Element 1: Grass_Summer_1
│   │   │   └── ...
│   │   ├── Grass Tiles Fall (List)
│   │   └── Grass Tiles Winter (List)
│   └── ...
```

---

## 🔍 TROUBLESHOOTING

### Grass không đổi màu:

1. **Kiểm tra tiles đã được gán chưa:**
   - Mở TileMapManager Inspector
   - Kiểm tra các list Grass Tiles có tiles chưa

2. **Kiểm tra số lượng tiles:**
   - Đảm bảo tất cả mùa có **CÙNG số lượng** tiles
   - Nếu Spring có 5 tiles, Summer/Fall/Winter cũng phải có 5 tiles

3. **Kiểm tra thứ tự tiles:**
   - Đảm bảo tiles được gán **CÙNG THỨ TỰ**
   - Element 0 của Spring = Element 0 của Summer

4. **Kiểm tra Console logs:**
   - Xem có warning về "Không tìm thấy" không
   - Xem có log "Đã đổi X grass tiles" không

### Grass đổi sai màu:

1. **Kiểm tra thứ tự tiles:**
   - Có thể tiles bị gán sai thứ tự
   - Đảm bảo Element 0 của tất cả mùa là cùng một loại grass

2. **Kiểm tra tên tiles:**
   - Code sẽ tìm tile theo tên nếu không tìm thấy theo reference
   - Đảm bảo tên tiles nhất quán

---

## 🔍 TROUBLESHOOTING: Grass Không Đổi Màu

### Vấn đề: Đổi mùa nhưng grass không đổi màu

**Các bước kiểm tra:**

#### 1. Kiểm tra Console Logs

Chạy game và xem Console (Window → General → Console):

**a) Kiểm tra tiles đã được gán chưa:**
```
[TileMapManager] Spring tiles: X, Summer: Y, Fall: Z, Winter: W
```
- Nếu **X, Y, Z, W = 0** → Chưa gán tiles trong Inspector
- **Giải pháp:** Gán tiles vào các list trong Inspector

**b) Kiểm tra event có được trigger không:**
- Nhấn phím **N** để đổi mùa (test)
- Tìm log: `[TileMapManager] OnSeasonChanged được gọi! Mùa mới: ...`
- Nếu **KHÔNG có log này** → Event không được trigger hoặc chưa subscribe
- **Giải pháp:** Kiểm tra `SeasonManager` có tồn tại trong scene không

**c) Kiểm tra kết quả đổi tiles:**
```
[TileMapManager] Đã đổi X grass tiles cho mùa ...
```
- Nếu **X = 0** và có log "Không tìm thấy: Y" → Tiles trong tilemap không khớp với tiles trong list
- **Giải pháp:** Xem bước 2

#### 2. Kiểm tra Tiles trong Tilemap có khớp với List không

**Vấn đề:** Tiles hiện tại trong `tm_Grass` tilemap không giống với tiles trong `grassTiles_Spring` list.

**Cách kiểm tra:**
1. Mở tilemap `tm_Grass` trong Scene
2. Chọn một grass tile bất kỳ
3. Xem tên tile đó trong Inspector
4. Kiểm tra xem tile đó có trong `grassTiles_Spring` list không

**Giải pháp:**
- **Option 1:** Thêm tile đó vào `grassTiles_Spring` list (và các mùa khác ở cùng index)
- **Option 2:** Thay thế tiles trong tilemap bằng tiles từ `grassTiles_Spring` list

#### 3. Kiểm tra Tiles đã được gán đầy đủ chưa

**Trong Inspector của TileMapManager:**
- ✅ `Grass Tiles Spring`: Size > 0, tất cả elements không null
- ✅ `Grass Tiles Summer`: Size = Spring, tất cả elements không null
- ✅ `Grass Tiles Fall`: Size = Spring, tất cả elements không null
- ✅ `Grass Tiles Winter`: Size = Spring, tất cả elements không null

**Nếu có element NULL:**
- Console sẽ log: `[TileMapManager] Target tile tại index X cho mùa Y là NULL!`
- **Giải pháp:** Gán tile vào element đó

#### 4. Kiểm tra SeasonManager

**Kiểm tra:**
- `SeasonManager` có tồn tại trong scene không?
- `TileMapManager.seasonManager` có được gán trong Inspector không?

**Nếu SeasonManager = null:**
- Console sẽ log: `[TileMapManager] SeasonManager là NULL!`
- **Giải pháp:** Gán `SeasonManager` vào field `seasonManager` trong Inspector

#### 5. Test thủ công

**Cách test nhanh:**
1. Chạy game
2. Nhấn phím **N** (hoặc phím bạn đã set trong `SeasonManager.forceChangeSeasonKey`)
3. Xem Console logs
4. Kiểm tra grass có đổi màu không

**Nếu vẫn không đổi:**
- Xem log chi tiết trong Console
- Kiểm tra từng bước trên

---

## 💡 TIPS

1. **Nếu chỉ có 1 loại grass tile:**
   - Gán cùng 1 tile vào tất cả các mùa (sẽ không đổi màu nhưng không lỗi)

2. **Nếu có nhiều loại grass tiles:**
   - Tạo danh sách đầy đủ cho mỗi mùa
   - Đảm bảo thứ tự giống nhau

3. **Tối ưu hiệu suất:**
   - Code chỉ đổi tiles khi mùa thay đổi (không chạy mỗi frame)
   - Chỉ đổi tiles thực sự khác nhau

4. **Animated Grass (Tùy chọn):**
   - Nếu muốn grass có animation, có thể dùng Animated Tile
   - Nhưng vẫn cần swap Animated Tile theo mùa

---

## 🎯 KẾT QUẢ

Sau khi setup:
- ✅ Grass sẽ tự động đổi màu khi mùa thay đổi
- ✅ Mùa Đông: Grass trắng/tuyết
- ✅ Mùa Xuân: Grass xanh tươi
- ✅ Mùa Hạ: Grass xanh đậm
- ✅ Mùa Thu: Grass vàng/nâu

---

**Chúc bạn setup thành công! 🎮**

