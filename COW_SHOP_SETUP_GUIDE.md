# Hướng Dẫn Setup Cow Shop trong Scene

Hệ thống shop cho cows đã được tích hợp vào shop hiện tại (cùng shop với chickens). Dưới đây là hướng dẫn setup trong Unity Scene.

## 📋 Tổng Quan

Shop hiện tại (`ChickenShopManager`) đã được cập nhật để hỗ trợ cả **chickens** và **cows**. Khi mua cow, hệ thống sẽ tự động activate cow slot tương tự như chicken.

## 🔧 Các Bước Setup

### 1. Tạo AnimalShopDatabase Asset (nếu chưa có)

**Lưu ý**: Nếu đã có `ChickenShopDatabase.asset`, bạn có thể:
- Đổi tên file asset thành `AnimalShopDatabase.asset` trong Unity Editor (click chuột phải > Rename)
- Hoặc tạo mới: `Create > Shop > Animal Database`

1. Trong Unity Editor, click chuột phải trong Project window
2. Chọn `Create > Shop > Animal Database`
3. Đặt tên: `AnimalShopDatabase`
4. Lưu vào thư mục: `Assets/Assets/Items/AnimalFarm/`

### 2. Tạo CowShopItem Assets cho từng Cow

1. Click chuột phải trong Project window
2. Chọn `Create > Shop > Cow Item`
3. Đặt tên: `Cow_01`, `Cow_02`, etc.
4. Cấu hình từng item:
   - **Slot ID**: Phải trùng với `slotId` trong `CowSlot` component trong scene (ví dụ: `cow_slot_01`)
   - **Display Name**: Tên hiển thị trong shop (ví dụ: "Cow 1")
   - **Icon**: Sprite icon cho cow
   - **Price**: Giá mua (Gold)

### 3. Thêm Cows vào AnimalShopDatabase

1. Mở `AnimalShopDatabase` asset (tại `Assets/Assets/Items/AnimalFarm/AnimalShopDatabase.asset` hoặc `ChickenShopDatabase.asset` nếu chưa đổi tên)
2. Trong Inspector, tìm section **"Cows (Unlock)"**
3. Thêm các `CowShopItem` đã tạo vào list
4. Đảm bảo `slotId` của mỗi `CowShopItem` khớp với `slotId` trong scene

### 4. Setup Cow Slots trong Scene

Với mỗi vị trí muốn đặt cow:

1. Tạo GameObject mới (hoặc dùng prefab có sẵn)
2. Đặt tên: `CowSlot_01`, `CowSlot_02`, etc.
3. Thêm component `CowSlot`:
   - **Slot Id**: Phải khớp với `slotId` trong `CowShopItem` (ví dụ: `cow_slot_01`)
   - **Cow**: Kéo Cow prefab (có `CowAI` component) vào đây, hoặc để trống để tự động tìm trong children
   - **Unlocked By Default**: `false` (cow sẽ bị ẩn cho đến khi mua)

4. Đảm bảo Cow prefab có:
   - Component `CowAI`
   - Component `CowMilker` (để vắt sữa)
   - GameObject ban đầu nên `SetActive(false)` (sẽ được activate khi mua)

### 5. Setup CowSpawner trong Scene

1. Tìm GameObject có `ChickenSpawner` (hoặc tạo mới)
2. Thêm component `CowSpawner` vào cùng GameObject (hoặc GameObject riêng)
3. `CowSpawner` sẽ tự động tìm tất cả `CowSlot` trong children khi chạy game

### 6. Setup CowUnlockStorage trong Scene

1. Tìm GameObject có `ChickenUnlockStorage` (hoặc tạo mới)
2. Thêm component `CowUnlockStorage` vào cùng GameObject (hoặc GameObject riêng)
3. Component này sẽ tự động lưu/tải trạng thái unlocked của cows

### 7. Cập Nhật ChickenShopManager trong Scene

1. Tìm GameObject có `ChickenShopManager` component
2. Trong Inspector, thêm references:
   - **Cow Spawner**: Kéo `CowSpawner` GameObject vào
   - **Cow Unlock Storage**: Kéo `CowUnlockStorage` GameObject vào
3. Đảm bảo **Database** đã được gán `AnimalShopDatabase` asset (có chứa chickens, cows và items)

### 8. Kiểm Tra AnimalShopDatabase Asset

Mở `AnimalShopDatabase.asset` và đảm bảo:
- **Chickens**: List các chicken items
- **Cows**: List các cow items (mới thêm)
- **Items**: List các items có thể mua (như Grain, Can_Milk_Empty, etc.)

## 🎮 Cách Hoạt Động

1. **Khi mua Cow**:
   - Player click vào cow trong shop
   - Hệ thống kiểm tra đủ vàng
   - Trừ vàng từ wallet
   - Unlock cow slot (lưu vào `CowUnlockStorage`)
   - Activate cow trong scene (thông qua `CowSpawner`)

2. **Khi load game**:
   - `CowSpawner` tự động load danh sách unlocked từ `CowUnlockStorage`
   - Activate tất cả cows đã mua

## 📝 Lưu Ý Quan Trọng

1. **Slot ID phải khớp**: `CowShopItem.slotId` phải trùng với `CowSlot.slotId`
2. **Cow prefab**: Phải có `CowAI` component và ban đầu nên inactive
3. **Database**: Phải thêm cows vào `AnimalShopDatabase` (chứa cả chickens, cows và items cho động vật)
4. **UI**: Shop UI hiện tại sẽ tự động hiển thị cả chickens và cows
5. **Đổi tên asset**: Nếu đang dùng `ChickenShopDatabase.asset`, nên đổi tên thành `AnimalShopDatabase.asset` để phù hợp với tên class mới

## 🔍 Debug

Nếu cows không xuất hiện sau khi mua, kiểm tra:
1. Console logs: `[CowShop]` hoặc `[CowSpawner]` để xem lỗi
2. Đảm bảo `CowSlot.slotId` khớp với `CowShopItem.slotId`
3. Kiểm tra `CowSpawner` có tìm thấy `CowSlot` không
4. Kiểm tra `CowUnlockStorage` có lưu đúng không

## 📂 Cấu Trúc Files

```
Assets/Assets/
├── Scripts/
│   ├── ScriptableObject/
│   │   ├── CowShopItem.cs          (ScriptableObject cho cow items)
│   │   └── CowShopDatabase.cs       (ScriptableObject cho database - không dùng, chỉ để tham khảo)
│   ├── Animals/
│   │   ├── CowSlot.cs               (Component cho cow slots)
│   │   ├── CowSpawner.cs            (Manager cho cow slots)
│   │   └── CowUnlockStorage.cs      (Storage cho unlocked cows)
│   └── NPC/
│       ├── ChickenSeller/
│       │   ├── ChickenShopManager.cs (Đã cập nhật để hỗ trợ cows)
│       │   └── ChickenShopUI.cs      (Đã cập nhật để hiển thị cows)
│       └── CowSeller/
│           ├── CowShopManager.cs     (Có thể dùng riêng nếu muốn)
│           ├── CowShopUI.cs          (Có thể dùng riêng nếu muốn)
│           └── CowShopRowUI.cs       (Có thể dùng riêng nếu muốn)
└── Items/AnimalFarm/
    └── AnimalShopDatabase.asset       (Chứa chickens, cows và items cho động vật)
```

## ✅ Checklist Setup

- [ ] Tạo `CowShopItem` assets cho từng cow
- [ ] Thêm cows vào `AnimalShopDatabase.asset` (hoặc đổi tên `ChickenShopDatabase.asset` thành `AnimalShopDatabase.asset`)
- [ ] Tạo `CowSlot` GameObjects trong scene với `slotId` đúng
- [ ] Thêm `CowSpawner` component vào scene
- [ ] Thêm `CowUnlockStorage` component vào scene
- [ ] Cập nhật `ChickenShopManager` với references đến `CowSpawner` và `CowUnlockStorage`
- [ ] Test mua cow trong game
- [ ] Test load game để đảm bảo cows đã mua vẫn active

