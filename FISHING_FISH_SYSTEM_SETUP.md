# Hướng dẫn Setup Hệ thống Cá (Fish System)

## Tổng quan

Hệ thống cá cho phép player bắt được cá ngẫu nhiên khi minigame thành công. Mỗi loại cá có tỷ lệ xuất hiện (spawnRate) khác nhau.

## Cấu trúc

- **FishData**: ScriptableObject chứa thông tin cá (tên, icon, spawnRate, sellPrice)
- **FishDatabase**: ScriptableObject chứa danh sách tất cả các loại cá
- **FishManager**: Component quản lý random cá và trả về ItemData
- **ItemData**: ScriptableObject cho mỗi cá (để thêm vào inventory)

## BƯỚC 1: Tạo ItemData cho mỗi loại cá

1. Right-click trong Project → `Create → Farm → Item Data`
2. Đặt tên: `Fish_[TênCá]` (ví dụ: `Fish_Salmon`, `Fish_Tuna`)
3. Cấu hình:
   - **Item Name**: `[TênCá]` (ví dụ: `Salmon`, `Tuna`)
   - **Icon**: Kéo sprite icon của cá vào
   - **Item Type**: `Fish` (quan trọng!)
   - **Tool Type**: `None`
   - **Buy Price**: `0` (không thể mua cá)
   - **Sell Price**: Giá bán cá (ví dụ: `50`, `100`)

**Lưu ý**: Tên ItemData.itemName phải TRÙNG với FishData.itemName!

---

## BƯỚC 2: Tạo FishData cho mỗi loại cá

1. Right-click trong Project → `Create → Farm → Fish Data`
2. Đặt tên: `FishData_[TênCá]` (ví dụ: `FishData_Salmon`)
3. Cấu hình:
   - **Item Name**: `[TênCá]` (phải TRÙNG với ItemData.itemName!)
   - **Icon**: Kéo sprite icon của cá vào (giống ItemData)
   - **Spawn Rate**: `0-100` (tỷ lệ xuất hiện, số càng cao càng dễ bắt)
     - Ví dụ: Cá hiếm = `10`, Cá thường = `50`, Cá phổ biến = `80`
   - **Sell Price**: Giá bán cá (giống ItemData)
   - **Description**: Mô tả về cá (optional)
   - **Item Data**: Kéo ItemData tương ứng vào đây (quan trọng!)

**Ví dụ spawnRate:**
- Cá hiếm (Rare): `5-15%`
- Cá thường (Common): `30-50%`
- Cá phổ biến (Common+): `60-80%`

---

## BƯỚC 3: Tạo FishDatabase

1. Right-click trong Project → `Create → Farm → Fish Database`
2. Đặt tên: `FishDatabase`
3. Trong Inspector:
   - **Fishes**: Kéo tất cả FishData vào đây (list)
   - Đảm bảo tất cả FishData đã được gán

---

## BƯỚC 4: Tạo FishManager GameObject

1. Trong Hierarchy, tạo GameObject mới: `FishManager`
2. Add Component: `FishManager` script
3. Cấu hình trong Inspector:
   - **Fish Database**: Kéo `FishDatabase` ScriptableObject vào
   - **Item Manager**: (Optional) Kéo ItemManager GameObject vào (hoặc để trống, sẽ tự tìm)
   - **Item Database**: (Optional) Kéo danh sách ItemData vào (hoặc để trống, sẽ tự tìm từ InventoryPersistence)

---

## BƯỚC 5: Kết nối với PlayerMovement

1. Chọn Player GameObject
2. Trong `PlayerMovement` component:
   - **Fish Manager**: Kéo `FishManager` GameObject vào
   - **Player**: Kéo Player GameObject vào (hoặc để trống, sẽ tự tìm)

---

## BƯỚC 6: Thêm ItemData vào ItemDatabase (nếu cần)

Để đảm bảo cá có thể được lưu/load từ Firebase, thêm ItemData của các cá vào:

1. Chọn GameObject có `InventoryPersistence` component
2. Trong **Fallback Item Database**, thêm tất cả ItemData của cá vào list

Hoặc:

1. Chọn GameObject có `ItemManager` component
2. Tạo Item prefab cho mỗi cá (nếu cần) và thêm vào **Items** array

---

## Cách hoạt động

1. Player câu cá thành công → `OnFishingMinigameSuccess()` được gọi
2. `FishManager.GetRandomFishItemData()` random một cá dựa trên spawnRate
3. Tìm ItemData tương ứng từ:
   - FishData.itemData (reference trực tiếp)
   - ItemManager (theo itemName)
   - ItemDatabase (theo itemName)
4. Thêm ItemData vào inventory của Player
5. Inventory UI tự động cập nhật

---

## Ví dụ Setup

### Cá 1: Salmon (Cá hồi - Hiếm)
- **ItemData**: 
  - Item Name: `Salmon`
  - Item Type: `Fish`
  - Sell Price: `100`
- **FishData**:
  - Item Name: `Salmon`
  - Spawn Rate: `15%`
  - Item Data: Kéo ItemData `Salmon` vào

### Cá 2: Tuna (Cá ngừ - Thường)
- **ItemData**:
  - Item Name: `Tuna`
  - Item Type: `Fish`
  - Sell Price: `50`
- **FishData**:
  - Item Name: `Tuna`
  - Spawn Rate: `50%`
  - Item Data: Kéo ItemData `Tuna` vào

### Cá 3: Sardine (Cá mòi - Phổ biến)
- **ItemData**:
  - Item Name: `Sardine`
  - Item Type: `Fish`
  - Sell Price: `20`
- **FishData**:
  - Item Name: `Sardine`
  - Spawn Rate: `80%`
  - Item Data: Kéo ItemData `Sardine` vào

---

## Tính toán SpawnRate

Tỷ lệ xuất hiện của mỗi cá được tính dựa trên spawnRate của nó so với tổng spawnRate:

```
Tỷ lệ cá A = (SpawnRate của A) / (Tổng SpawnRate của tất cả cá) × 100%
```

**Ví dụ:**
- Salmon: spawnRate = 15
- Tuna: spawnRate = 50
- Sardine: spawnRate = 80
- Tổng = 145

Tỷ lệ:
- Salmon: 15/145 = 10.3%
- Tuna: 50/145 = 34.5%
- Sardine: 80/145 = 55.2%

---

## Troubleshooting

### Không thêm được cá vào inventory?
- Kiểm tra `FishManager` đã được gán vào `PlayerMovement` chưa
- Kiểm tra `Player` đã được gán vào `PlayerMovement` chưa
- Kiểm tra `FishDatabase` đã được gán vào `FishManager` chưa
- Kiểm tra ItemData có `itemType = Fish` không
- Kiểm tra ItemData.itemName có TRÙNG với FishData.itemName không

### Random luôn trả về null?
- Kiểm tra `FishDatabase` có chứa ít nhất 1 FishData không
- Kiểm tra tất cả FishData có spawnRate > 0 không
- Xem Console logs để debug

### Không tìm thấy ItemData?
- Đảm bảo FishData.itemData đã được gán (reference trực tiếp)
- Hoặc đảm bảo ItemData đã được thêm vào ItemManager hoặc ItemDatabase
- Kiểm tra ItemData.itemName có TRÙNG với FishData.itemName không

---

## Lưu ý

1. **KHÔNG CẦN tạo Prefab** cho cá vì chỉ thêm vào inventory, không spawn vật thể
2. **ItemData.itemName PHẢI TRÙNG** với FishData.itemName
3. **ItemData.itemType PHẢI = Fish**
4. SpawnRate có thể là bất kỳ số nào (không nhất thiết tổng = 100), hệ thống sẽ tự động tính tỷ lệ

