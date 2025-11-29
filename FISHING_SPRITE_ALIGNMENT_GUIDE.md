# Hướng dẫn Align Sprite Fishing với Idle

## Vấn đề:
Sprite fishing có player bị lùi ra sau so với idle, khiến khi chuyển animation player bị dịch chuyển.

## Giải pháp:

### Bước 1: Kiểm tra Pivot Points

1. **Mở Sprite Editor** trong Unity:
   - Chọn texture chứa sprites
   - Click nút **Sprite Editor** ở Inspector

2. **Kiểm tra pivot của Idle sprite**:
   - Chọn một sprite idle (ví dụ: "Wait Idle_0")
   - Xem **Pivot** trong panel bên phải
   - Thường nên là: **Center** hoặc **Bottom Center**
   - Ghi lại giá trị **Custom Pivot** nếu có (ví dụ: X=0.5, Y=0.5)

3. **Kiểm tra pivot của Fishing sprite**:
   - Chọn một sprite fishing (ví dụ: "FishingCastingSide_0")
   - So sánh pivot với idle
   - **Phải giống hệt nhau!**

### Bước 2: Điều chỉnh Crop/Border của Fishing Sprites

Nếu pivot đã giống nhau nhưng vẫn bị lệch, cần điều chỉnh crop:

#### Cách 1: Thêm Space ở phía trước (nếu player bị lùi ra sau)

1. Trong **Sprite Editor**, chọn tất cả fishing sprites
2. Điều chỉnh **Border** hoặc crop:
   - **L (Left)**: Tăng giá trị để thêm space bên trái
   - Ví dụ: Nếu idle có L=0, fishing có thể cần L=2 hoặc L=3
   - Điều chỉnh cho đến khi vị trí character align với idle

#### Cách 2: Điều chỉnh Position trong Sprite Editor

1. Chọn fishing sprite
2. Trong panel **Sprite**, điều chỉnh **Position**:
   - **X**: Giảm giá trị để di chuyển sprite sang trái (nếu player bị lùi ra sau)
   - Ví dụ: Nếu idle có X=26, fishing có thể cần X=23 hoặc X=24
3. Điều chỉnh **W (Width)** nếu cần để giữ kích thước

#### Cách 3: Sử dụng Slice Settings

1. Trong **Sprite Editor**, chọn **Slice** ở góc trên
2. Điều chỉnh **Pivot** cho tất cả fishing sprites:
   - Set về **Bottom** hoặc **Center** (giống idle)
   - Hoặc dùng **Custom** với giá trị giống idle

### Bước 3: Kiểm tra Alignment

1. **Apply** các thay đổi trong Sprite Editor
2. **Test trong game**:
   - Chuyển từ idle sang fishing animation
   - Kiểm tra xem player có còn bị dịch chuyển không
   - Nếu vẫn còn, tiếp tục điều chỉnh

### Bước 4: Fine-tuning

Nếu vẫn chưa perfect:

1. **Đo khoảng cách dịch chuyển**:
   - Chạy game và quan sát
   - Ví dụ: player dịch sang phải 0.3 units

2. **Điều chỉnh trong Sprite Editor**:
   - Tăng/giảm **Border Left** hoặc **Position X** tương ứng
   - Test lại

## Lưu ý quan trọng:

1. **Pivot phải giống nhau** cho tất cả sprites (idle và fishing)
2. **Vị trí character trong bounding box** phải tương đối giống nhau
3. **Kích thước bounding box** có thể khác, nhưng vị trí character so với pivot phải giống

## Ví dụ cụ thể:

### Nếu player fishing bị lùi ra sau 2 pixels so với idle:

1. Mở Sprite Editor
2. Chọn tất cả fishing sprites
3. Tăng **Border Left** thêm 2 pixels
4. Hoặc giảm **Position X** đi 2 pixels
5. Apply và test

### Nếu player fishing bị lùi ra sau và thấp hơn:

1. Điều chỉnh cả **Border Left** và **Border Bottom**
2. Hoặc điều chỉnh cả **Position X** và **Position Y**

## Tips:

- **Sử dụng Grid Snap** trong Sprite Editor để dễ align
- **So sánh trực tiếp** idle và fishing sprite cạnh nhau
- **Test thường xuyên** sau mỗi lần điều chỉnh
- **Backup** texture gốc trước khi chỉnh sửa

## Nếu vẫn không được:

Có thể cần chỉnh sửa texture gốc trong image editor (Photoshop, GIMP, etc.):
1. Thêm padding/space ở phía trước fishing sprites
2. Đảm bảo character ở cùng vị trí tương đối trong frame
3. Re-import vào Unity và setup lại sprites

