# 🎬 Hướng Dẫn Quay Clip Demo Game "Little Valley"

## 📋 Tổng Quan

Clip demo ngắn gọn (30-60 giây) nên tập trung vào các tính năng chính, gameplay loop và điểm nổi bật của game.

---

## ✅ Danh Sách Cần Quay (Theo Thứ Tự Ưu Tiên)

### 🎯 **PHẦN 1: Mở Đầu & Giới Thiệu (5-10 giây)**
- [ ] **Màn hình Main Menu** - Hiển thị logo, UI đẹp
- [ ] **Click nút Play** - Chuyển sang Login Scene
- [ ] **Login Scene** - Show màn hình đăng nhập Firebase

---

### 🌱 **PHẦN 2: Gameplay Cốt Lõi - Farming (15-20 giây)**
- [ ] **Nhân vật di chuyển** - Show camera follow, animation mượt mà
- [ ] **Đào đất** (dig soil) - Click vào grass để đào thành soil
- [ ] **Tưới nước** - Đổ nước vào soil để thành wet soil
- [ ] **Trồng hạt giống** - Mở inventory, chọn seed, trồng vào đất
- [ ] **Thu hoạch** - Show cây lớn lên (time-lapse hoặc skip time), click để thu hoạch

---

### 🏪 **PHẦN 3: Hệ Thống Shop & Economy (10-15 giây)**
- [ ] **Mở Seed Shop** - Tương tác với NPC, mở shop UI
- [ ] **Mua hạt giống** - Show UI mua, trừ Gold, thêm vào inventory
- [ ] **Hiển thị Gold** - Show số Gold hiện tại, tăng lên sau khi bán

---

### 🐓 **PHẦN 4: Chăn Nuôi Động Vật (10-15 giây)**
- [ ] **Xây Coop/Barn** - Vào Building Shop, mua và đặt building
- [ ] **Mua gà/bò** - Vào Chicken/Cow Shop, mua animal
- [ ] **Chăm sóc động vật** - Cho ăn (feeder), thu trứng/sữa
- [ ] **Thu hoạch sản phẩm** - Nhặt trứng, vắt sữa

---

### 🎣 **PHẦN 5: Fishing Minigame (5-10 giây)**
- [ ] **Đi đến hồ nước** - Nhân vật di chuyển đến vị trí câu cá
- [ ] **Bắt đầu câu** - Click vào hồ, show fishing minigame UI
- [ ] **Chơi minigame** - Show sweet spot bar, player phải giữ trong vùng vàng
- [ ] **Bắt được cá** - Show success, cá được thêm vào inventory

---

### 📊 **PHẦN 6: Leaderboard & Social (5 giây)**
- [ ] **Mở Leaderboard** - Click vào button Leaderboard
- [ ] **Hiển thị ranking** - Show top players với Gold, highlight player hiện tại

---

### 🌍 **PHẦN 7: Hệ Thống Thời Gian & Mùa (5-10 giây)**
- [ ] **Day/Night Cycle** - Show ánh sáng thay đổi (nếu có trong clip)
- [ ] **Season Clock** - Show UI hiển thị mùa (Spring/Summer/Fall/Winter)
- [ ] **Weather** - Show mưa (nếu có)

---

### 📦 **PHẦN 8: Inventory & Storage (5 giây)**
- [ ] **Mở Inventory** - Click vào inventory button, show items
- [ ] **Chest/Storage** - Mở chest, lưu/trữ items

---

### 🎯 **PHẦN 9: Quest System (5 giây - Optional)**
- [ ] **Quest UI** - Mở quest panel, show daily quest
- [ ] **Complete quest** - Hoàn thành quest, nhận reward

---

## 🎨 **Tips Khi Quay**

### ⚠️ **Quan Trọng:**
1. **Gameplay mượt mà** - Đảm bảo FPS ổn định (ít nhất 30fps)
2. **UI rõ ràng** - Zoom in vào các phần UI quan trọng
3. **Show Gold/Currency** - Luôn hiển thị số Gold để thấy progression
4. **Time-lapse cho farming** - Có thể dùng debug command để skip thời gian cho cây lớn nhanh
5. **Chuẩn bị data test** - Có sẵn account với Gold, items để demo mượt mà

### 📐 **Góc Quay:**
- **Wide shot** cho gameplay chính (farming, building)
- **Close-up** cho UI interactions (shop, inventory)
- **Smooth camera** - Tránh camera shake, giữ camera ổn định

### ⏱️ **Timing:**
- **Mỗi action** chỉ cần 2-3 giây
- **Transition** giữa các scene nhanh (fade hoặc cut)
- **Highlight moments** - Thu hoạch, bắt cá, mua item (giữ lâu hơn 1 chút)

---

## 📝 **Script Ngắn Gọn (Tùy Chọn)**

Nếu có voiceover, script có thể là:

```
"Little Valley - Game nông trại thú vị!"
"Trồng trọt, chăn nuôi, và khám phá thế giới rộng lớn"
"Mua bán, xây dựng, và cạnh tranh trên bảng xếp hạng"
"Trải nghiệm chu kỳ ngày đêm và 4 mùa đầy sinh động"
```

---

## 🔧 **Lệnh Debug Hữu Ích (Nếu Cần)**

- Skip time để cây lớn nhanh (nếu có debug command)
- Add Gold để demo shop dễ dàng
- Force change season để show season system

---

## 📌 **Checklist Trước Khi Quay**

- [ ] Game chạy mượt, không lag
- [ ] UI đã setup đầy đủ
- [ ] Test account có đủ Gold và items
- [ ] Tất cả tính năng đã test kỹ
- [ ] Screen resolution phù hợp (1920x1080 hoặc 16:9)
- [ ] Tắt debug UI (nếu có)

---

## 🎬 **Thứ Tự Quay Đề Xuất (Cho Clip 30-60 Giây)**

1. **0-5s**: Main Menu → Start Game
2. **5-20s**: Farming loop (đào → tưới → trồng → thu hoạch)
3. **20-30s**: Shop (mua seed) → Building (xây coop)
4. **30-40s**: Animal (mua gà → cho ăn → thu trứng)
5. **40-50s**: Fishing minigame (câu cá thành công)
6. **50-60s**: Leaderboard → End với logo/title

---

**Chúc bạn quay clip thành công! 🎉**

