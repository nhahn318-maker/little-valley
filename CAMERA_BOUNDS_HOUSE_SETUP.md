# Hướng Dẫn Setup Camera Bounds Cho Nhà
## Camera sẽ theo player vào nhà

---

## 🎯 VẤN ĐỀ

Khi player đi vào nhà, camera không theo vào vì bounds hiện tại chỉ bao gồm map bên ngoài, không bao gồm nhà.

---

## ✅ GIẢI PHÁP

Có 2 cách:

### **Cách 1: Tăng Bounds Hiện Tại (Dễ nhất)** ⭐ Khuyên dùng

Mở rộng bounds hiện tại để bao gồm cả nhà.

#### Bước 1: Tìm Main Camera
1. Trong Hierarchy, tìm `Main Camera`
2. Chọn camera

#### Bước 2: Tăng Manual Bounds
1. Trong Inspector, tìm component `Camera Follow Player 2D`
2. Tìm section **Manual Bounds**
3. **Tăng Size** để bao gồm cả nhà:
   - **X**: Tăng thêm chiều rộng nhà (ví dụ: từ 100 → 120)
   - **Y**: Tăng thêm chiều cao nhà (ví dụ: từ 100 → 120)
4. **Điều chỉnh Center** nếu cần để bounds bao quanh cả nhà

#### Bước 3: Test
1. Play game
2. Đi vào nhà
3. Camera sẽ theo vào

**Ưu điểm**: Dễ setup, không cần thay đổi nhiều

---

### **Cách 2: Dùng Multiple Bounds (Chính xác hơn)**

Tạo bounds riêng cho nhà và tự động chuyển đổi khi vào nhà.

#### Bước 1: Tìm Main Camera
1. Trong Hierarchy, tìm `Main Camera`
2. Chọn camera

#### Bước 2: Bật Multiple Bounds
1. Trong Inspector, tìm component `Camera Follow Player 2D`
2. ✅ **Use Multiple Bounds** = true

#### Bước 3: Setup Bounds cho Map Ngoài (Index 0)
1. Tìm **Map Bounds Configs** → **Element 0**
2. **Name**: `"Farm Map"` (hoặc tên map ngoài)
3. Gán bounds cho map ngoài:
   - **World Collider**: Collider của map ngoài (nếu có)
   - **Master Tilemap**: Tilemap Ground của map ngoài
   - **Bounds Root**: Root GameObject của map ngoài

#### Bước 4: Setup Bounds cho Nhà (Index 1)
1. Tìm **Map Bounds Configs** → **Element 1**
2. **Name**: `"HomeMap"` (hoặc tên location của nhà - phải khớp với `targetLocationId` trong DoorWarp)
3. Gán bounds cho nhà:
   - **World Collider**: Collider của nhà (nếu có)
   - **Master Tilemap**: Tilemap Ground của nhà (nếu có)
   - **Bounds Root**: Root GameObject của nhà (LocationManager location)

**Lưu ý**: Tên trong **Name** phải khớp hoặc chứa `targetLocationId` trong `DoorWarp` component của cửa nhà.

#### Bước 5: Test
1. Play game
2. Đi vào nhà
3. Camera sẽ tự động chuyển sang bounds của nhà
4. Đi ra ngoài
5. Camera sẽ tự động chuyển về bounds của map ngoài

**Ưu điểm**: Chính xác hơn, mỗi khu vực có bounds riêng

---

## 🔍 KIỂM TRA

### Nếu camera vẫn không theo vào nhà:

1. **Kiểm tra WarpManager:**
   - Đảm bảo `DoorWarp` có `targetLocationId` đúng
   - Đảm bảo LocationManager có location với ID đó

2. **Kiểm tra Camera Bounds:**
   - Nếu dùng Cách 1: Kiểm tra Manual Bounds đã đủ lớn chưa
   - Nếu dùng Cách 2: 
     - Kiểm tra `useMultipleBounds` = true
     - Kiểm tra Element 1 đã được setup chưa
     - Kiểm tra Name có khớp với `targetLocationId` không

3. **Kiểm tra Console:**
   - Xem có log `[WarpManager] Đã chuyển sang map bounds` không
   - Xem có warning/error gì không

---

## 📝 VÍ DỤ SETUP

### Cách 1: Manual Bounds

```
Main Camera
├── Camera Follow Player 2D
│   ├── Use Multiple Bounds: ❌ (false)
│   ├── Manual Bounds:
│   │   ├── Center: (0, 0, 0)
│   │   └── Size: (150, 120, 0)  ← Tăng để bao gồm cả nhà
│   └── ...
```

### Cách 2: Multiple Bounds

```
Main Camera
├── Camera Follow Player 2D
│   ├── Use Multiple Bounds: ✅ (true)
│   ├── Map Bounds Configs:
│   │   ├── Element 0: "Farm Map"
│   │   │   ├── Master Tilemap: Ground (map ngoài)
│   │   │   └── Bounds Root: FarmMap (Transform)
│   │   └── Element 1: "HomeMap"  ← Phải khớp với DoorWarp.targetLocationId
│   │       ├── Master Tilemap: Ground (nhà)
│   │       └── Bounds Root: HomeMap (Transform)
│   └── Current Bounds Index: 0
```

---

## 🎯 KẾT QUẢ

Sau khi setup:
- ✅ Camera sẽ theo player vào nhà
- ✅ Camera sẽ theo player ra ngoài
- ✅ Bounds tự động chuyển đổi khi warp

---

## 💡 TIPS

1. **Nếu nhà nhỏ hơn map ngoài:**
   - Dùng Cách 2 (Multiple Bounds) để chính xác hơn

2. **Nếu nhà lớn hoặc có nhiều phòng:**
   - Có thể thêm Element 2, 3 cho các phòng khác

3. **Tên Location ID:**
   - Đảm bảo `DoorWarp.targetLocationId` khớp với `MapBoundsConfig.name`
   - Hoặc name chứa locationId (code tự động tìm)

---

**Chúc bạn setup thành công! 🎮**

