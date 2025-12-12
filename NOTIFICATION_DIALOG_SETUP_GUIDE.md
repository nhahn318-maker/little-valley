# Hướng Dẫn Setup Notification Dialog

## Tổng Quan

Notification Dialog đơn giản - chỉ gồm 1 Image (background) và 1 Text để hiển thị thông báo khi trồng seed không đúng mùa.

Ví dụ: "Không thể trồng Cà chua vào mùa Xuân. Hãy đợi đến mùa: Hạ"

---

## 🎨 BƯỚC 1: TẠO UI STRUCTURE TRONG UNITY

### 1.1. Tạo NotificationDialog GameObject

1. **Mở scene game chính** (scene có Canvas)
2. **Tìm Canvas** trong Hierarchy (hoặc tạo mới nếu chưa có)
3. **Right-click Canvas** → `Create Empty`
4. **Đặt tên**: `NotificationDialog`

### 1.2. Tạo Dialog Panel (Image Background)

1. **Right-click `NotificationDialog`** → `UI → Image`
2. **Đặt tên**: `DialogPanel`
3. **Cấu hình Rect Transform**:
   - **Anchor Presets**: Center (giữ Alt để set pivot)
   - **Width**: `600`
   - **Height**: `200`
   - **Pos X**: `0`
   - **Pos Y**: `0`

4. **Cấu hình Image Component**:
   - **Source Image**: (Có thể để null hoặc dùng sprite background)
   - **Color**: `(50, 50, 50, 240)` - Màu xám đậm, hơi trong suốt
   - **Image Type**: `Simple`

5. **Thêm Canvas Group** (quan trọng cho fade animation):
   - **Select `DialogPanel`**
   - **Add Component** → `Canvas Group`
   - **Alpha**: `0` (ban đầu ẩn)
   - **Interactable**: ✅
   - **Blocks Raycasts**: ✅

### 1.3. Tạo Message Text

1. **Right-click `DialogPanel`** → `UI → Text - TextMeshPro` (hoặc `Text`)
2. **Đặt tên**: `MessageText`
3. **Cấu hình Rect Transform**:
   - **Anchor Presets**: Stretch-Stretch (giữ Alt + Shift)
   - **Left**: `20`
   - **Right**: `20`
   - **Top**: `20`
   - **Bottom**: `20`

4. **Cấu hình TextMeshProUGUI** (hoặc Text):
   - **Text**: `"Thông báo"`
   - **Font Size**: `24`
   - **Alignment**: Center (căn giữa)
   - **Color**: `White` (255, 255, 255, 255)
   - **Wrapping**: ✅ (cho phép xuống dòng)

---

## 🔧 BƯỚC 2: GÁN SCRIPT VÀ CẤU HÌNH

### 2.1. Thêm NotificationDialog Script

1. **Select `NotificationDialog`** GameObject
2. **Add Component** → Tìm `Notification Dialog` (script đã tạo)
3. **Gán các references**:
   - **Dialog Panel**: Kéo `DialogPanel` vào
   - **Message Text**: Kéo `MessageText` vào

### 2.2. Cấu hình Settings

Trong **Notification Dialog** component:

- **Auto Close Time**: `3` (tự động đóng sau 3 giây)
- **Fade Speed**: `5` (tốc độ fade in/out)

---

## 🎨 BƯỚC 3: STYLING (Tùy chọn - Làm đẹp UI)

### 3.1. Thêm Shadow/Outline cho Text (Khuyến nghị)

1. **Select `MessageText`**
2. **Add Component** → `Shadow` hoặc `Outline`
3. **Cấu hình Shadow**:
   - **Effect Color**: `Black` (0, 0, 0, 128)
   - **Effect Distance**: `(2, -2)`

Giúp text dễ đọc hơn trên background tối.

---

## ✅ BƯỚC 4: TEST

### 4.1. Test trong Editor

1. **Play game**
2. **Trong Console**, gõ lệnh test:
   ```csharp
   NotificationDialog.ShowInfo("Đây là thông báo test!", 3f);
   ```

3. **Hoặc test từ code**:
   - Thử trồng crop không đúng mùa
   - Thử trồng khi không đủ hạt giống

### 4.2. Test thông báo

```csharp
// Thông báo không thể trồng crop vào mùa này
NotificationDialog.ShowCropSeasonError("Cà chua", "Xuân", new string[] { "Hạ" });

// Thông báo không đủ hạt giống
NotificationDialog.ShowInsufficientItemError("Hạt giống Cà chua", 1, 0);
```

---

## 📋 CẤU TRÚC HIERARCHY HOÀN CHỈNH

```
Canvas
└── NotificationDialog
    └── DialogPanel (Image + CanvasGroup)
        └── MessageText (TextMeshProUGUI)
```

---

## 🎯 SỬ DỤNG TRONG CODE

### Hiển thị thông báo:

```csharp
// Thông báo không thể trồng crop vào mùa này (tự động gọi khi trồng sai mùa)
NotificationDialog.ShowCropSeasonError("Cà chua", "Xuân", new string[] { "Hạ" });

// Thông báo không đủ hạt giống (tự động gọi khi không đủ seed)
NotificationDialog.ShowInsufficientItemError("Hạt giống Cà chua", 1, 0);

// Hiển thị thông báo tùy chỉnh
if (NotificationDialog.Instance != null)
{
    NotificationDialog.Instance.ShowMessage(
        "Thông báo tùy chỉnh của bạn",
        3f  // Tự đóng sau 3 giây
    );
}
```

---

## 🔍 TROUBLESHOOTING

### Dialog không hiển thị:

1. **Kiểm tra DialogPanel có active không**
2. **Kiểm tra Canvas Group Alpha** (phải > 0 khi show)
3. **Kiểm tra Canvas có active không**
4. **Kiểm tra NotificationDialog.Instance** có null không

### Dialog không tự đóng:

1. **Kiểm tra Auto Close Time** > 0
2. **Kiểm tra có coroutine đang chạy không**

### Text bị cắt:

1. **Tăng Width/Height của DialogPanel**
2. **Kiểm tra Rect Transform của MessageText** (phải có padding đủ)

### Dialog che mất UI khác:

1. **Điều chỉnh Canvas Sort Order**
2. **Đặt NotificationDialog ở cuối Hierarchy** (render sau)

---

## 💡 TIPS

1. **Responsive Design**: Dùng Anchor Presets để dialog tự scale theo màn hình
2. **Animation**: Thêm scale animation để dialog mượt hơn
3. **Sound**: Có thể thêm sound effect khi hiển thị dialog
4. **Queue System**: Có thể mở rộng để queue nhiều thông báo nếu cần

---

**Chúc bạn setup thành công! 🎮**

