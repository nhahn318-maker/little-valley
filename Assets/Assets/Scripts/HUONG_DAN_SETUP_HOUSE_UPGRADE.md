# 🏠 Hướng Dẫn Setup House Upgrade System

## 📋 Tổng Quan

Hệ thống upgrade house đơn giản:
- **Level 1**: `PlayerHome` (ngoài) + `HomeInside` (trong)
- **Level 2**: `UpgradeHome` (ngoài) + `UpgradeHome_Inside` (trong)

Khi upgrade, sẽ inactive nhà cũ và active nhà mới.

---

## 🎯 Bước 1: Setup GameObjects Trong Scene

### 1.1. Cấu trúc Hierarchy

```
Scene
├── PlayerHome (GameObject) - Nhà level 1 ngoài
│   └── Door (có DoorWarp script)
├── HomeInside (GameObject) - Nhà level 1 trong
│   └── DoorOut (có DoorWarp script để ra ngoài)
│   └── WarpSpawnAnchor (spawn point khi vào)
│
├── UpgradeHome (GameObject) - Nhà level 2 ngoài
│   └── Door (có DoorWarp script)
└── UpgradeHome_Inside (GameObject) - Nhà level 2 trong
    └── DoorOut (có DoorWarp script để ra ngoài)
    └── WarpSpawnAnchor (spawn point khi vào)
```

### 1.2. Setup Ban Đầu

**Quan trọng:** 
- `PlayerHome` và `HomeInside` mặc định **Active = true**
- `UpgradeHome` và `UpgradeHome_Inside` mặc định **Active = false**

---

## 🚪 Bước 2: Setup Warp System

### 2.1. Setup DoorWarp cho PlayerHome (Level 1)

1. Tìm GameObject `Door` trong `PlayerHome`
2. Gắn script `DoorWarp` vào
3. Cấu hình:
   - **Target Location Id**: `"Home_Inside"`
   - **Anchor Id**: `"Home_Inside"` (hoặc ID của WarpSpawnAnchor trong HomeInside)
   - **Keep Current Location Active**: `true`
   - **Keep Location Id Override**: `"Outside"` (tên location map ngoài)

### 2.2. Setup DoorWarp cho UpgradeHome (Level 2)

1. Tìm GameObject `Door` trong `UpgradeHome`
2. Gắn script `DoorWarp` vào
3. Cấu hình:
   - **Target Location Id**: `"UpgradeHome_Inside"` (hoặc `"Home_Inside"` nếu dùng chung location)
   - **Anchor Id**: `"UpgradeHome_Inside"` (hoặc ID của WarpSpawnAnchor trong UpgradeHome_Inside)
   - **Keep Current Location Active**: `true`
   - **Keep Location Id Override**: `"Outside"`

### 2.3. Setup WarpSpawnAnchor

**Trong HomeInside:**
1. Tạo Empty GameObject: `SpawnAnchor_Home`
2. Gắn script `WarpSpawnAnchor`
3. Set **Location Id**: `"Home_Inside"`

**Trong UpgradeHome_Inside:**
1. Tạo Empty GameObject: `SpawnAnchor_Upgrade`
2. Gắn script `WarpSpawnAnchor`
3. Set **Location Id**: `"UpgradeHome_Inside"` (hoặc `"Home_Inside"` nếu muốn dùng chung)

### 2.4. Setup Door Ra Ngoài

**Trong HomeInside:**
- GameObject `DoorOut` có `DoorWarp`:
  - **Target Location Id**: `"Outside"`
  - **Anchor Id**: `"Outside"` (hoặc spawn point ngoài nhà)
  - **Keep Current Location Active**: `false`

**Trong UpgradeHome_Inside:**
- GameObject `DoorOut` có `DoorWarp`:
  - **Target Location Id**: `"Outside"`
  - **Anchor Id**: `"Outside"`
  - **Keep Current Location Active**: `false`

---

## 📍 Bước 3: Setup LocationManager

1. Tìm GameObject có `LocationManager` trong scene
2. Trong Inspector, mở mảng `Locations`
3. Thêm/Update các locations:

### Cách 1: Dùng chung location ID (Đơn giản)

```
Locations:
- ID: "Home_Inside"
  Root: (Sẽ được update tự động bởi HouseUpgradeManager)
  
- ID: "Outside"
  Root: (Map ngoài)
```

HouseUpgradeManager sẽ tự động update `Root` của `"Home_Inside"` dựa trên level.

### Cách 2: Dùng location ID riêng (Phức tạp hơn)

```
Locations:
- ID: "Home_Inside"
  Root: HomeInside
  
- ID: "UpgradeHome_Inside"
  Root: UpgradeHome_Inside
  
- ID: "Outside"
  Root: (Map ngoài)
```

Nếu dùng cách này, cần update DoorWarp để dùng đúng location ID.

---

## 🔧 Bước 4: Setup HouseUpgradeManager

1. Tạo Empty GameObject: `HouseUpgradeManager`
2. Gắn script `HouseUpgradeManager` vào
3. Trong Inspector, cấu hình:

### References:
- **Player Wallet**: Kéo Wallet component vào
- **Database Manager**: Kéo FirebaseDatabaseManager vào
- **Location Manager**: Kéo LocationManager vào

### House Levels:
- **Player Home**: Kéo GameObject `PlayerHome` vào
- **Home Inside**: Kéo GameObject `HomeInside` vào
- **Upgrade Home**: Kéo GameObject `UpgradeHome` vào
- **Upgrade Home Inside**: Kéo GameObject `UpgradeHome_Inside` vào

### Upgrade Cost:
- **Upgrade Cost**: `5000` (hoặc giá bạn muốn)

---

## 🎮 Bước 5: Test

### Test Level 1 (Ban đầu):
1. Play game
2. Đi vào `PlayerHome` → Warp vào `HomeInside` ✅
3. Đi ra ngoài từ `HomeInside` → Warp ra `Outside` ✅

### Test Upgrade:
1. Đảm bảo có đủ vàng
2. Gọi `HouseUpgradeManager.Instance.UpgradeHouse()` từ code hoặc UI
3. Verify:
   - `PlayerHome` và `HomeInside` → **Inactive** ✅
   - `UpgradeHome` và `UpgradeHome_Inside` → **Active** ✅

### Test Level 2 (Sau upgrade):
1. Đi vào `UpgradeHome` → Warp vào `UpgradeHome_Inside` ✅
2. Đi ra ngoài từ `UpgradeHome_Inside` → Warp ra `Outside` ✅

---

## 🔄 Bước 6: Setup UI (Tùy chọn)

Nếu muốn có UI để upgrade:

```csharp
// Ví dụ button click
public void OnUpgradeButtonClick()
{
    if (HouseUpgradeManager.Instance != null)
    {
        if (HouseUpgradeManager.Instance.CanUpgrade())
        {
            HouseUpgradeManager.Instance.UpgradeHouse();
            // Show success message
        }
        else
        {
            // Show error (không đủ vàng hoặc đã đạt max level)
        }
    }
}
```

---

## 📝 Lưu Ý Quan Trọng

1. **Location ID Consistency:**
   - Nếu dùng chung location ID `"Home_Inside"`, HouseUpgradeManager sẽ tự update root
   - Nếu dùng riêng (`"Home_Inside"` và `"UpgradeHome_Inside"`), phải setup DoorWarp đúng ID

2. **Active State:**
   - Ban đầu: Level 1 active, Level 2 inactive
   - Sau upgrade: Level 1 inactive, Level 2 active

3. **WarpSpawnAnchor:**
   - Mỗi interior cần có WarpSpawnAnchor với Location ID đúng
   - Nếu dùng chung location ID, cả 2 anchor có thể dùng cùng Location ID

4. **DoorWarp:**
   - Cửa vào nhà: `Keep Current Location Active = true`
   - Cửa ra ngoài: `Keep Current Location Active = false`

---

## 🐛 Troubleshooting

### Warp không hoạt động sau upgrade

**Nguyên nhân:** LocationManager chưa được update

**Giải pháp:**
1. Verify `HouseUpgradeManager.UpdateLocationManager()` được gọi
2. Check log: `[HouseUpgradeManager] Updated LocationManager...`
3. Nếu không, gọi `HouseUpgradeManager.Instance.UpdateLocationManager()` manually

### Vẫn warp vào nhà cũ sau upgrade

**Nguyên nhân:** GameObject vẫn active hoặc LocationManager root chưa đổi

**Giải pháp:**
1. Verify `UpgradeHome` và `UpgradeHome_Inside` đã active
2. Verify `PlayerHome` và `HomeInside` đã inactive
3. Check LocationManager root đã đổi chưa

### Player spawn sai vị trí

**Nguyên nhân:** WarpSpawnAnchor không đúng hoặc chưa được register

**Giải pháp:**
1. Check WarpSpawnAnchor có Location ID đúng không
2. Verify anchor được register (check log: `[WarpManager] Cached anchor...`)

---

**Chúc bạn setup thành công! 🎉**

