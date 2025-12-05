# Hướng Dẫn Setup Camera Bounds
## Camera không đi ra ngoài map khi player đến rìa

---

## 📋 TỔNG QUAN

Script `CameraFollowClamp2D` đã có sẵn tính năng bounds, chỉ cần setup đúng là camera sẽ tự động chặn lại ở rìa map.

**Tính năng**:
- ✅ Camera tự động clamp trong bounds của map
- ✅ Không thấy phần ngoài map
- ✅ Hỗ trợ nhiều cách setup bounds (Collider, Tilemap, Manual)

---

## 🚀 CÁCH SETUP

### Bước 1: Tìm Camera Script

1. **Tìm Main Camera** trong scene:
   - Trong Hierarchy, tìm `Main Camera`
   - Hoặc tìm GameObject có component `CameraFollowClamp2D`

2. **Kiểm tra Component**:
   - Đảm bảo có component `CameraFollowClamp2D`
   - Nếu chưa có, thêm: `Add Component → Camera Follow Clamp 2D`

---

### Bước 2: Setup Bounds (Chọn 1 trong 4 cách)

#### **Cách 1: Dùng Tilemap (Khuyên dùng - Dễ nhất)**

1. **Tìm Tilemap Ground**:
   - Trong Hierarchy, tìm Tilemap `Ground` (hoặc `tm_Ground`)
   - Đây là tilemap nền của map

2. **Gán vào Camera**:
   - Chọn `Main Camera`
   - Trong `CameraFollowClamp2D` component
   - Kéo `Ground` Tilemap vào field **Master Tilemap**

3. **Test**:
   - Chạy game
   - Di chuyển player đến rìa map
   - Camera sẽ dừng lại, không đi ra ngoài

**Ưu điểm**: Tự động tính bounds từ tilemap, không cần setup thủ công

---

#### **Cách 2: Dùng Collider (Chính xác nhất)**

1. **Tạo Collider cho Map**:
   - Tạo empty GameObject: `MapBounds`
   - Thêm component `Composite Collider 2D` (hoặc `Box Collider 2D`)
   - Đặt collider bao quanh toàn bộ map

2. **Gán vào Camera**:
   - Chọn `Main Camera`
   - Trong `CameraFollowClamp2D` component
   - Kéo `MapBounds` GameObject vào field **World Collider**

3. **Test**:
   - Chạy game và test

**Ưu điểm**: Chính xác nhất, có thể tùy chỉnh bounds dễ dàng

---

#### **Cách 3: Dùng Bounds Root (Tự động từ Renderers)**

1. **Tìm Map Root**:
   - Tìm GameObject chứa toàn bộ map (ví dụ: `Map`, `World`, `Level`)
   - GameObject này chứa tất cả sprites/renderers của map

2. **Gán vào Camera**:
   - Chọn `Main Camera`
   - Trong `CameraFollowClamp2D` component
   - Kéo Map Root vào field **Bounds Root**

3. **Test**:
   - Chạy game và test

**Ưu điểm**: Tự động tính từ tất cả renderers trong map

---

#### **Cách 4: Manual Bounds (Thủ công)**

1. **Tính Bounds thủ công**:
   - Xác định kích thước map (ví dụ: 100x100 units)
   - Xác định vị trí center (ví dụ: (0, 0, 0))

2. **Gán vào Camera**:
   - Chọn `Main Camera`
   - Trong `CameraFollowClamp2D` component
   - Tìm section **Manual Bounds**
   - Set **Center**: Vị trí center của map
   - Set **Size**: Kích thước map

3. **Test**:
   - Chạy game và test

**Ưu điểm**: Kiểm soát hoàn toàn, không phụ thuộc vào objects khác

---

### Bước 3: Tùy chỉnh Clamp Padding (Optional)

1. **Clamp Padding**:
   - Trong `CameraFollowClamp2D` component
   - Tìm **Clamp Padding**
   - **X**: Padding ngang (dương = chừa mép, âm = ép sát)
   - **Y**: Padding dọc

**Ví dụ**:
- `(0, 0)`: Camera sát rìa map
- `(1, 1)`: Camera chừa 1 unit từ rìa map
- `(-0.5, -0.5)`: Camera ép sát thêm 0.5 unit

---

## 📝 VÍ DỤ SETUP HOÀN CHỈNH

### Setup với Tilemap Ground

```
Main Camera
├── CameraFollowClamp2D
│   ├── Target: Player (Transform)
│   ├── Offset: (0, 0, -10)
│   ├── Master Tilemap: Ground (Tilemap) ← Gán vào đây
│   ├── Clamp Padding: (0, 0)
│   ├── Use Smooth Damp: ✅
│   └── Smooth Time: 0.15
```

### Setup với Collider

```
Main Camera
├── CameraFollowClamp2D
│   ├── Target: Player (Transform)
│   ├── Offset: (0, 0, -10)
│   ├── World Collider: MapBounds (CompositeCollider2D) ← Gán vào đây
│   ├── Clamp Padding: (0, 0)
│   └── ...
```

---

## 🔧 TROUBLESHOOTING

### Vấn đề 1: Camera vẫn đi ra ngoài map

**Nguyên nhân**:
- Bounds chưa được setup
- Tilemap/Collider chưa được gán
- Bounds không đúng

**Giải pháp**:
1. Kiểm tra **Master Tilemap** hoặc **World Collider** đã được gán chưa
2. Kiểm tra `hasBounds` = true (xem trong code hoặc debug)
3. Gọi `RebuildBounds()` để tính lại bounds

### Vấn đề 2: Camera bị giật khi đến rìa

**Nguyên nhân**:
- Smooth damp quá nhanh
- Bounds không đúng

**Giải pháp**:
1. Tăng **Smooth Time** lên 0.2-0.3
2. Kiểm tra bounds đã đúng chưa

### Vấn đề 3: Camera không follow player

**Nguyên nhân**:
- Target chưa được gán
- Camera script bị disable

**Giải pháp**:
1. Kiểm tra **Target** đã được gán Player chưa
2. Kiểm tra component `CameraFollowClamp2D` đang enabled

### Vấn đề 4: Bounds không đúng với map

**Nguyên nhân**:
- Tilemap chưa được compress bounds
- Collider chưa được update

**Giải pháp**:
1. **Với Tilemap**: 
   - Chọn Tilemap
   - `Inspector → Tilemap → Compress Bounds`
   - Gọi `RebuildBounds()` trong camera script

2. **Với Collider**:
   - Đảm bảo collider bao quanh đúng map
   - Update collider nếu map thay đổi

---

## 💡 TIPS & BEST PRACTICES

1. **Ưu tiên Tilemap**:
   - Dùng **Master Tilemap** (Ground) là cách dễ nhất
   - Tự động tính bounds từ tilemap
   - Không cần setup thủ công

2. **Compress Bounds**:
   - Sau khi vẽ map, nhớ `Compress Bounds` cho tilemap
   - Gọi `RebuildBounds()` trong camera script

3. **Clamp Padding**:
   - Dùng padding nhỏ (0-1) để camera không quá sát rìa
   - Padding âm nếu muốn camera đi sát rìa hơn

4. **Multiple Maps**:
   - Khi chuyển map, gọi `RebuildAndSnap()` để update bounds
   - Hoặc dùng `SetBoundsSources()` để set bounds mới

---

## 🎯 CODE EXAMPLES

### Gọi RebuildBounds() khi cần

```csharp
// Trong script khác, khi map thay đổi
CameraFollowClamp2D cameraFollow = Camera.main.GetComponent<CameraFollowClamp2D>();
if (cameraFollow != null)
{
    cameraFollow.RebuildBounds();
    // Hoặc
    cameraFollow.RebuildAndSnap(); // Rebuild + snap về player
}
```

### Set bounds từ code

```csharp
CameraFollowClamp2D cameraFollow = Camera.main.GetComponent<CameraFollowClamp2D>();
if (cameraFollow != null)
{
    // Set từ Tilemap
    Tilemap groundTilemap = FindObjectOfType<Tilemap>();
    cameraFollow.SetBoundsSources(null, groundTilemap, null);
    cameraFollow.RebuildBounds();
    
    // Hoặc set từ Collider
    Collider2D mapCollider = GameObject.Find("MapBounds").GetComponent<Collider2D>();
    cameraFollow.SetBoundsSources(mapCollider, null, null);
    cameraFollow.RebuildBounds();
}
```

---

## ✅ CHECKLIST

### Setup Camera Bounds:
- [ ] Tìm Main Camera trong scene
- [ ] Kiểm tra có component `CameraFollowClamp2D`
- [ ] Chọn 1 trong 4 cách setup bounds:
  - [ ] Master Tilemap (Ground)
  - [ ] World Collider
  - [ ] Bounds Root
  - [ ] Manual Bounds
- [ ] Gán bounds source vào camera
- [ ] Test camera không đi ra ngoài map
- [ ] Tùy chỉnh Clamp Padding nếu cần

### Optional:
- [ ] Compress Bounds cho tilemap
- [ ] Gọi RebuildBounds() khi map thay đổi
- [ ] Test trên nhiều vị trí khác nhau

---

## 🎯 KẾT QUẢ

Sau khi setup, camera sẽ:
- ✅ Tự động clamp trong bounds của map
- ✅ Không đi ra ngoài map khi player đến rìa
- ✅ Không thấy phần ngoài map
- ✅ Smooth movement khi đến rìa

**Lưu ý**: Script đã có sẵn, chỉ cần setup bounds là xong!

**Chúc bạn thành công!** 🎮✨

