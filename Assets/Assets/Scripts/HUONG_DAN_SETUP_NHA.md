# Hướng Dẫn Setup Warp Cho Các Nhà Khác

Dựa trên cơ chế warp hiện tại đã setup cho nhà của player (`Home_Inside`), đây là cách setup cho các nhà khác:

## Các Nhà Cần Setup
- `SeedSeller_Home_Inside` (Nhà của Seed Seller)
- `CropBuyer_Home_Inside` (Nhà của Crop Buyer)
- `BuildingSeller_Home_Inside` (Nhà của Building Seller)

## Bước 1: Đăng Ký Location Trong LocationManager

1. Mở scene `PlayScene`
2. Tìm GameObject có script `LocationManager`
3. Trong Inspector, mở rộng mảng `Locations`
4. Thêm các location mới (nếu chưa có):
   - **Location ID**: `SeedSeller_Home_Inside`
     - **Root**: Kéo GameObject `SeedSeller_Home_Inside` từ hierarchy vào đây
   
   - **Location ID**: `CropBuyer_Home_Inside`
     - **Root**: Kéo GameObject `CropBuyer_Home_Inside` từ hierarchy vào đây
   
   - **Location ID**: `BuildingSeller_Home_Inside`
     - **Root**: Kéo GameObject `BuildingSeller_Home_Inside` từ hierarchy vào đây

> **Lưu ý**: Location ID phải khớp CHÍNH XÁC với tên trong code (phân biệt hoa thường)

## Bước 2: Đặt WarpSpawnAnchor Trong Mỗi Nhà

1. Vào bên trong mỗi nhà (ví dụ: `SeedSeller_Home_Inside`)
2. Tạo một Empty GameObject tại vị trí muốn player spawn khi vào nhà
3. Đặt tên: `SpawnAnchor_SeedSeller` (hoặc tên dễ nhớ)
4. Gắn script `WarpSpawnAnchor` vào GameObject này
5. Trong Inspector, set `Location Id` = `SeedSeller_Home_Inside` (hoặc ID bạn muốn dùng)

**Lặp lại cho các nhà khác:**
- `CropBuyer_Home_Inside`: `Location Id` = `CropBuyer_Home_Inside`
- `BuildingSeller_Home_Inside`: `Location Id` = `BuildingSeller_Home_Inside`

> **Lưu ý**: `Location Id` trong `WarpSpawnAnchor` phải khớp với `anchorId` trong `DoorWarp` (xem bước 3)

## Bước 3: Gắn DoorWarp Script Vào Cửa Của Các Nhà

1. Tìm cửa của mỗi nhà (có thể là GameObject có collider trigger)
2. Gắn script `DoorWarp` vào GameObject cửa
3. Cấu hình trong Inspector:

### Cho Nhà Seed Seller:
- **Target Location Id**: `SeedSeller_Home_Inside`
- **Anchor Id**: `SeedSeller_Home_Inside` (hoặc ID bạn đã set trong WarpSpawnAnchor)
- **Spawn Point**: (Optional) Kéo một Transform vào đây làm vị trí fallback
- **Keep Current Location Active**: `true` (để giữ map ngoài active khi vào nhà)
- **Keep Location Id Override**: `Outside` (hoặc tên location map ngoài của bạn)

### Cho Nhà Crop Buyer:
- **Target Location Id**: `CropBuyer_Home_Inside`
- **Anchor Id**: `CropBuyer_Home_Inside`
- **Keep Current Location Active**: `true`
- **Keep Location Id Override**: `Outside`

### Cho Nhà Building Seller:
- **Target Location Id**: `BuildingSeller_Home_Inside`
- **Anchor Id**: `BuildingSeller_Home_Inside`
- **Keep Current Location Active**: `true`
- **Keep Location Id Override**: `Outside`

## Bước 4: Setup Cửa Để Ra Ngoài (Từ Trong Nhà Ra Ngoài)

Trong mỗi nhà, cần một cửa để warp ra ngoài:

1. Tạo hoặc tìm GameObject cửa trong nhà
2. Gắn script `DoorWarp` vào
3. Cấu hình:
   - **Target Location Id**: `Outside` (hoặc tên location map ngoài của bạn)
   - **Anchor Id**: `Outside` (hoặc ID của WarpSpawnAnchor ở map ngoài)
   - **Keep Current Location Active**: `false` (không cần giữ nhà active khi ra ngoài)

## Bước 5: Kiểm Tra Collider

Đảm bảo cửa có:
- **Collider2D** component (BoxCollider2D hoặc CircleCollider2D)
- **Is Trigger** = `true`
- **Tag** của player phải là `"Player"`

## Tóm Tắt Cấu Trúc

```
LocationManager
├── Locations[]
    ├── Home_Inside → Home_Inside GameObject
    ├── SeedSeller_Home_Inside → SeedSeller_Home_Inside GameObject
    ├── CropBuyer_Home_Inside → CropBuyer_Home_Inside GameObject
    └── BuildingSeller_Home_Inside → BuildingSeller_Home_Inside GameObject

Mỗi nhà:
├── WarpSpawnAnchor (vị trí spawn)
│   └── Location Id = "SeedSeller_Home_Inside"
└── DoorWarp (cửa vào)
    ├── Target Location Id = "SeedSeller_Home_Inside"
    ├── Anchor Id = "SeedSeller_Home_Inside"
    └── Keep Current Location Active = true
```

## Debug Tips

Nếu warp không hoạt động, kiểm tra:
1. Console log có báo lỗi không?
2. Location ID có khớp chính xác không? (phân biệt hoa thường)
3. WarpSpawnAnchor có được đăng ký không? (check log `[WarpManager] Cached anchor`)
4. Collider của cửa có `isTrigger = true` không?
5. Player có tag `"Player"` không?

## Ví Dụ Code Setup (Nếu Cần)

Nếu bạn muốn setup tự động bằng code, có thể tham khảo:

```csharp
// Trong LocationManager, đảm bảo có:
locations = new Loc[] {
    new Loc { id = "Home_Inside", root = homeInsideGO },
    new Loc { id = "SeedSeller_Home_Inside", root = seedSellerHomeGO },
    new Loc { id = "CropBuyer_Home_Inside", root = cropBuyerHomeGO },
    new Loc { id = "BuildingSeller_Home_Inside", root = buildingSellerHomeGO }
};
```

