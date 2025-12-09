# Sửa Lỗi Naming Conflict - Warp Spawn Anchors

## 🐛 VẤN ĐỀ

Khi warp từ Town về Home, player lại spawn ở Beach thay vì Home.

**Nguyên nhân:** Location Id bị trùng giữa các maps:
- Beach map có SpawnAnchor với Location Id = `FromTown`
- Home map cũng có SpawnAnchor với Location Id = `FromTown`

Khi WarpManager cache anchors, anchor sau sẽ ghi đè anchor trước trong Dictionary, dẫn đến tìm sai anchor.

---

## ✅ GIẢI PHÁP: Đổi Location Id để tránh conflict

### Quy tắc đặt tên mới:
**Format:** `[MapĐích]_From[MapNguồn]`

Ví dụ:
- `Home_FromTown` - Spawn trong Home khi về từ Town
- `Beach_FromTown` - Spawn trong Beach khi vào từ Town
- `Town_FromHome` - Spawn trong Town khi vào từ Home
- `Town_FromBeach` - Spawn trong Town khi về từ Beach

---

## 🔧 CÁCH SỬA

### 1. Home Map

**SpawnAnchor trong Home:**
- Đổi Location Id từ `FromTown` → `Home_FromTown`

**MapWarpPoint trong Town (đi về Home):**
- Đổi Target Spawn Anchor Id từ `FromTown` → `Home_FromTown`

---

### 2. Town Map

**SpawnAnchor trong Town (từ Home vào):**
- Giữ nguyên Location Id = `FromHome` (hoặc đổi thành `Town_FromHome` để nhất quán)

**SpawnAnchor trong Town (từ Beach về):**
- Đổi Location Id từ `FromBeach` → `Town_FromBeach`

**MapWarpPoint trong Beach (đi về Town):**
- Đổi Target Spawn Anchor Id từ `FromBeach` → `Town_FromBeach`

---

### 3. Beach Map

**SpawnAnchor trong Beach:**
- Đổi Location Id từ `FromTown` → `Beach_FromTown`

**MapWarpPoint trong Town (đi về Beach):**
- Đổi Target Spawn Anchor Id từ `FromTown` → `Beach_FromTown`

---

## 📊 BẢNG TÓM TẮT

### Home Map:
| SpawnAnchor | Location Id Cũ | Location Id Mới |
|-------------|----------------|-----------------|
| Từ Town về | `FromTown` | `Home_FromTown` |

### Town Map:
| SpawnAnchor | Location Id Cũ | Location Id Mới |
|-------------|----------------|-----------------|
| Từ Home vào | `FromHome` | `Town_FromHome` (hoặc giữ nguyên) |
| Từ Beach về | `FromBeach` | `Town_FromBeach` |

### Beach Map:
| SpawnAnchor | Location Id Cũ | Location Id Mới |
|-------------|----------------|-----------------|
| Từ Town vào | `FromTown` | `Beach_FromTown` |

---

## 🔄 CẬP NHẬT MAPWARPPOINT

### MapWarpPoint trong Town → Home:
- **Target Location Id:** `Home` (giữ nguyên)
- **Target Spawn Anchor Id:** `Home_FromTown` (đổi từ `FromTown`)

### MapWarpPoint trong Town → Beach:
- **Target Location Id:** `Beach` (giữ nguyên)
- **Target Spawn Anchor Id:** `Beach_FromTown` (đổi từ `FromTown`)

### MapWarpPoint trong Beach → Town:
- **Target Location Id:** `Town` (giữ nguyên)
- **Target Spawn Anchor Id:** `Town_FromBeach` (đổi từ `FromBeach`)

---

## ✅ CHECKLIST SAU KHI SỬA

### Home Map:
- [ ] SpawnAnchor có Location Id = `Home_FromTown`
- [ ] Không còn SpawnAnchor nào với Location Id = `FromTown`

### Town Map:
- [ ] SpawnAnchor từ Home có Location Id = `Town_FromHome` (hoặc `FromHome`)
- [ ] SpawnAnchor từ Beach có Location Id = `Town_FromBeach`
- [ ] MapWarpPoint về Home có Target Spawn Anchor Id = `Home_FromTown`
- [ ] MapWarpPoint về Beach có Target Spawn Anchor Id = `Beach_FromTown`

### Beach Map:
- [ ] SpawnAnchor có Location Id = `Beach_FromTown`
- [ ] Không còn SpawnAnchor nào với Location Id = `FromTown`
- [ ] MapWarpPoint về Town có Target Spawn Anchor Id = `Town_FromBeach`

---

## 🧪 TEST SAU KHI SỬA

1. **Test Home → Town → Home:**
   - Từ Home đi Town → spawn ở `Town_FromHome`
   - Từ Town về Home → spawn ở `Home_FromTown` ✅

2. **Test Town → Beach → Town:**
   - Từ Town đi Beach → spawn ở `Beach_FromTown`
   - Từ Beach về Town → spawn ở `Town_FromBeach` ✅

3. **Kiểm tra Console:**
   - Mở Console khi test
   - Xem log `[WarpManager] Danh sách anchors hiện có`
   - Đảm bảo không có Location Id trùng nhau

---

## 💡 LƯU Ý

1. **Location Id phải unique** trong toàn bộ scene
2. **Format:** `[MapĐích]_From[MapNguồn]` giúp dễ nhớ và tránh conflict
3. **Sau khi đổi Location Id**, phải đổi cả Target Spawn Anchor Id trong MapWarpPoint tương ứng
4. **Kiểm tra Console logs** để đảm bảo không còn conflict

---

## 🎯 VÍ DỤ ĐẦY ĐỦ

### Setup hoàn chỉnh với naming mới:

**Home Map:**
- SpawnAnchor: Location Id = `Home_FromTown`

**Town Map:**
- SpawnAnchor từ Home: Location Id = `Town_FromHome`
- SpawnAnchor từ Beach: Location Id = `Town_FromBeach`
- MapWarpPoint về Home: Target Spawn Anchor Id = `Home_FromTown`
- MapWarpPoint về Beach: Target Spawn Anchor Id = `Beach_FromTown`

**Beach Map:**
- SpawnAnchor: Location Id = `Beach_FromTown`
- MapWarpPoint về Town: Target Spawn Anchor Id = `Town_FromBeach`

---

Chúc bạn sửa thành công! 🎮

