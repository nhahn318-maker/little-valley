# Thiết Kế Gameplay Hoàn Chỉnh - Little Valley
## Tài liệu thiết kế gameplay loop, progression và balance

---

## 📋 MỤC LỤC

1. [Tổng Quan Gameplay Loop](#tổng-quan-gameplay-loop)
2. [Progression System](#progression-system)
3. [Goals & Objectives](#goals--objectives)
4. [Economy Balance](#economy-balance)
5. [Engagement Mechanics](#engagement-mechanics)
6. [Daily/Weekly/Monthly Goals](#dailyweeklymonthly-goals)
7. [Rewards & Incentives](#rewards--incentives)
8. [Implementation Roadmap](#implementation-roadmap)

---

## 🎮 TỔNG QUAN GAMEPLAY LOOP

### Core Loop (Vòng Lặp Cốt Lõi)

```
┌─────────────────────────────────────────┐
│  1. PLAN (Lập kế hoạch)                │
│     - Xem mục tiêu hôm nay             │
│     - Quyết định trồng gì, làm gì      │
│     - Kiểm tra tài nguyên              │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  2. ACT (Hành động)                     │
│     - Trồng trọt                        │
│     - Chăn nuôi                         │
│     - Câu cá                            │
│     - Khai thác tài nguyên              │
│     - Tương tác với NPCs               │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  3. HARVEST (Thu hoạch)                │
│     - Thu hoạch cây trồng               │
│     - Thu sản phẩm động vật             │
│     - Bắt cá                            │
│     - Thu thập tài nguyên               │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  4. SELL (Bán)                          │
│     - Bán sản phẩm để kiếm tiền         │
│     - Tối ưu giá bán                   │
│     - Quản lý inventory                 │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  5. UPGRADE (Nâng cấp)                 │
│     - Mua công cụ tốt hơn               │
│     - Xây dựng công trình mới           │
│     - Mở rộng trang trại                │
│     - Nâng cấp nhà                      │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  6. PROGRESS (Tiến bộ)                  │
│     - Hoàn thành quests                 │
│     - Mở khóa nội dung mới              │
│     - Tăng level                        │
│     - Thu thập achievements             │
└──────────────┬──────────────────────────┘
               │
               └───────────► Quay lại BƯỚC 1
```

### Daily Loop Chi Tiết

#### **Sáng (6:00 AM - 12:00 PM)**
1. **Thức dậy** (6:00 AM)
   - Nhận thông báo về quests mới
   - Xem thời tiết hôm nay
   - Kiểm tra mục tiêu ngày

2. **Chăm sóc động vật** (6:00 - 7:00 AM)
   - Cho gà ăn → Thu trứng
   - Cho bò ăn → Vắt sữa
   - Kiểm tra hạnh phúc động vật

3. **Trồng trọt** (7:00 - 9:00 AM)
   - Tưới nước cho cây (nếu cần)
   - Thu hoạch cây đã chín
   - Cuốc đất mới
   - Gieo hạt giống mới

4. **Khám phá** (9:00 AM - 12:00 PM)
   - Đi rừng chặt cây
   - Đi hồ câu cá
   - Thu thập foraging items

#### **Trưa (12:00 PM - 6:00 PM)**
5. **Tương tác xã hội** (12:00 - 2:00 PM)
   - Đi làng gặp NPCs
   - Tặng quà cho NPCs
   - Hoàn thành quests từ NPCs
   - Mua/bán tại shops

6. **Xây dựng** (2:00 - 4:00 PM)
   - Xây dựng công trình mới
   - Nâng cấp công trình
   - Trang trí trang trại

7. **Tối ưu** (4:00 - 6:00 PM)
   - Sắp xếp inventory
   - Chế tạo items (nếu có)
   - Chuẩn bị cho ngày mai

#### **Tối (6:00 PM - 2:00 AM)**
8. **Bán hàng** (6:00 - 8:00 PM)
   - Bán sản phẩm thu hoạch được
   - Tính toán lợi nhuận
   - Lập kế hoạch đầu tư

9. **Nghỉ ngơi** (8:00 PM - 2:00 AM)
   - Có thể tiếp tục khám phá
   - Hoặc đi ngủ sớm để có energy ngày mai
   - Nếu ngủ sau 2:00 AM → Mất energy ngày mai

---

## 📈 PROGRESSION SYSTEM

### Level System

#### **Player Level (Cấp độ người chơi)**
- **XP Sources** (Nguồn kinh nghiệm):
  - Trồng trọt: +5 XP/cây trồng, +10 XP/cây thu hoạch
  - Chăn nuôi: +15 XP/sản phẩm động vật
  - Câu cá: +10 XP/cá bắt được
  - Hoàn thành quest: +50-200 XP tùy quest
  - Khám phá: +5 XP/item thu thập

- **Level Benefits** (Lợi ích khi lên cấp):
  - **Level 2**: Mở khóa công cụ tốt hơn
  - **Level 5**: Mở khóa cây trồng mới
  - **Level 10**: Mở khóa công trình mới
  - **Level 15**: Mở khóa khu vực mới
  - **Level 20**: Mở khóa tính năng đặc biệt

#### **Skill Levels** (Cấp độ kỹ năng)

**1. Farming Skill** (Kỹ năng trồng trọt)
- **Level 1-5**: Trồng cây cơ bản
- **Level 6-10**: Mở khóa cây trồng hiếm
- **Level 11-15**: Tăng chất lượng sản phẩm
- **Level 16-20**: Giảm thời gian trồng

**2. Animal Skill** (Kỹ năng chăn nuôi)
- **Level 1-5**: Chăn nuôi cơ bản
- **Level 6-10**: Mở khóa động vật mới
- **Level 11-15**: Tăng sản lượng động vật
- **Level 16-20**: Tự động hóa chăn nuôi

**3. Fishing Skill** (Kỹ năng câu cá)
- **Level 1-5**: Câu cá cơ bản
- **Level 6-10**: Mở khóa cá hiếm
- **Level 11-15**: Dễ bắt cá hơn
- **Level 16-20**: Cá chất lượng cao hơn

**4. Mining Skill** (Kỹ năng khai thác)
- **Level 1-5**: Khai thác cơ bản
- **Level 6-10**: Mở khóa tầng mỏ mới
- **Level 11-15**: Tăng tài nguyên thu được
- **Level 16-20**: Tìm thấy gems hiếm

**5. Foraging Skill** (Kỹ năng thu thập)
- **Level 1-5**: Thu thập cơ bản
- **Level 6-10**: Tìm thấy items hiếm
- **Level 11-15**: Tăng số lượng items
- **Level 16-20**: Items chất lượng cao

### Progression Gates (Cổng tiến bộ)

#### **Gate 1: First Harvest (Ngày 3-5)**
- **Yêu cầu**: Thu hoạch 10 cây trồng đầu tiên
- **Mở khóa**: 
  - Shop bán hạt giống mới
  - Quest system
  - Achievement system

#### **Gate 2: First Animal (Ngày 7-10)**
- **Yêu cầu**: Kiếm đủ 500 gold
- **Mở khóa**:
  - Animal shop
  - Coop/Barn building
  - Animal care system

#### **Gate 3: First Building (Ngày 14-21)**
- **Yêu cầu**: Xây dựng Coop hoặc Barn đầu tiên
- **Mở khóa**:
  - Building upgrade system
  - More building types
  - Decoration system

#### **Gate 4: First Season Complete (Ngày 28)**
- **Yêu cầu**: Hoàn thành mùa đầu tiên
- **Mở khóa**:
  - Seasonal events
  - New crops for next season
  - Community Center (nếu có)

#### **Gate 5: First Year Complete (Ngày 112)**
- **Yêu cầu**: Hoàn thành năm đầu tiên
- **Mở khóa**:
  - Endgame content
  - Advanced features
  - New areas

---

## 🎯 GOALS & OBJECTIVES

### Short-term Goals (Mục tiêu ngắn hạn - 1-7 ngày)

#### **Day 1 Goals**
- [ ] Dọn dẹp 10 cỏ dại
- [ ] Gặp Thị trưởng
- [ ] Gặp Seed Seller
- [ ] Trồng cây đầu tiên
- **Reward**: 100 gold, Basic tools

#### **Day 2-3 Goals**
- [ ] Thu hoạch 5 cây trồng
- [ ] Bán sản phẩm đầu tiên
- [ ] Kiếm 200 gold
- **Reward**: Mở khóa shop mới, 50 XP

#### **Day 4-7 Goals**
- [ ] Thu hoạch 20 cây trồng
- [ ] Kiếm 500 gold
- [ ] Gặp tất cả NPCs chính
- **Reward**: Mở khóa Animal Shop, 100 XP

### Medium-term Goals (Mục tiêu trung hạn - 1-4 tuần)

#### **Week 1 Goals**
- [ ] Thu hoạch 50 cây trồng
- [ ] Kiếm 1000 gold
- [ ] Mua động vật đầu tiên
- [ ] Xây dựng Coop hoặc Barn
- **Reward**: Mở khóa building system, 200 XP

#### **Week 2 Goals**
- [ ] Thu hoạch 100 cây trồng
- [ ] Kiếm 2500 gold
- [ ] Có 3 động vật trở lên
- [ ] Nâng cấp công cụ đầu tiên
- **Reward**: Mở khóa tool upgrade, 300 XP

#### **Week 3-4 Goals**
- [ ] Hoàn thành mùa đầu tiên
- [ ] Kiếm 5000 gold
- [ ] Xây dựng 2 công trình trở lên
- [ ] Đạt Level 5
- **Reward**: Mở khóa seasonal events, 500 XP

### Long-term Goals (Mục tiêu dài hạn - 1-4 mùa)

#### **Season 1 Goals**
- [ ] Hoàn thành tất cả crops của mùa
- [ ] Kiếm 10000 gold
- [ ] Xây dựng trang trại cơ bản
- [ ] Đạt Level 10
- **Reward**: Mở khóa khu vực mới, 1000 XP

#### **Year 1 Goals**
- [ ] Hoàn thành tất cả 4 mùa
- [ ] Kiếm 50000 gold
- [ ] Xây dựng trang trại hoàn chỉnh
- [ ] Đạt Level 20
- [ ] Hoàn thành main story
- **Reward**: Endgame content, 5000 XP

### Achievement Goals (Mục tiêu thành tựu)

#### **Farming Achievements**
- 🌱 **First Crop**: Trồng cây đầu tiên
- 🌾 **Harvest Master**: Thu hoạch 1000 cây
- 💰 **Millionaire**: Kiếm 100000 gold
- 🏆 **Perfect Season**: Trồng tất cả crops của 1 mùa

#### **Animal Achievements**
- 🐔 **Chicken Keeper**: Có 10 con gà
- 🐄 **Cow Master**: Có 5 con bò
- 🥚 **Egg Collector**: Thu thập 100 trứng
- 🥛 **Milk Producer**: Thu thập 100 sữa

#### **Fishing Achievements**
- 🎣 **First Catch**: Bắt cá đầu tiên
- 🐟 **Fish Master**: Bắt 100 cá
- 🌊 **Rare Hunter**: Bắt 10 cá hiếm
- 🏅 **Perfect Catch**: Bắt cá perfect 10 lần

#### **Exploration Achievements**
- 🌲 **Tree Cutter**: Chặt 100 cây
- ⛏️ **Miner**: Khai thác 500 đá
- 🍄 **Forager**: Thu thập 50 foraging items
- 🗺️ **Explorer**: Khám phá tất cả khu vực

---

## 💰 ECONOMY BALANCE

### Income Sources (Nguồn thu nhập)

#### **1. Crop Sales** (Bán cây trồng)

| Crop | Buy Price | Sell Price | Profit | Days to Grow | Profit/Day |
|------|-----------|------------|--------|--------------|------------|
| Beetroot | 20 | 40 | 20 | 4 | 5 |
| Cabbage | 50 | 80 | 30 | 6 | 5 |
| Tomato | 50 | 60 | 10 | 4 | 2.5 |
| Watermelon | 80 | 250 | 170 | 13 | 13.1 |
| Strawberry | 100 | 120 | 20 | 8 | 2.5 |
| Grapes | 60 | 80 | 20 | 10 | 2 |
| Pumpkin | 100 | 320 | 220 | 13 | 16.9 |
| Grain | 10 | 20 | 10 | 4 | 2.5 |

**Balance Notes**:
- Cây ngắn ngày: Profit/Day thấp nhưng an toàn
- Cây dài ngày: Profit/Day cao nhưng rủi ro (có thể chết nếu không chăm sóc)
- Player nên cân bằng giữa 2 loại

#### **2. Animal Products** (Sản phẩm động vật)

| Animal | Buy Price | Product | Sell Price | Daily Profit | ROI Days |
|--------|-----------|---------|------------|--------------|----------|
| Chicken | 800 | Egg | 50 | 50 | 16 |
| Cow | 1500 | Milk | 125 | 125 | 12 |

**Balance Notes**:
- Động vật cần đầu tư ban đầu lớn
- ROI tốt sau 12-16 ngày
- Cần chăm sóc hàng ngày

#### **3. Fishing** (Câu cá)

| Fish Type | Sell Price | Rarity | Spawn Rate |
|-----------|------------|--------|------------|
| Common Fish | 20-50 | Common | 60% |
| Uncommon Fish | 50-100 | Uncommon | 30% |
| Rare Fish | 100-200 | Rare | 8% |
| Legendary Fish | 200-500 | Legendary | 2% |

**Balance Notes**:
- Fishing là nguồn thu nhập ổn định
- Không cần đầu tư ban đầu
- Phụ thuộc vào skill và may mắn

#### **4. Foraging** (Thu thập)

| Item | Sell Price | Spawn Rate |
|------|------------|------------|
| Berries | 10-30 | Common |
| Mushrooms | 30-50 | Uncommon |
| Flowers | 20-40 | Common |
| Rare Items | 100-200 | Rare |

**Balance Notes**:
- Thu nhập phụ, không ổn định
- Tốt cho early game
- Cần khám phá để tìm

### Expense Categories (Danh mục chi tiêu)

#### **1. Seeds** (Hạt giống)
- **Early game**: 20-100 gold/seed
- **Mid game**: 50-200 gold/seed
- **Late game**: 100-500 gold/seed

#### **2. Animals** (Động vật)
- **Chicken**: 800 gold
- **Cow**: 1500 gold
- **Future animals**: 2000-5000 gold

#### **3. Buildings** (Công trình)
- **Coop**: 4000 gold + 300 wood + 100 stone
- **Barn**: 6000 gold + 350 wood + 150 stone
- **Shed**: 15000 gold + 300 wood
- **Greenhouse**: 35000 gold + 1000 wood + 500 stone

#### **4. Tools & Upgrades** (Công cụ & nâng cấp)
- **Basic Tools**: 500-1000 gold
- **Upgraded Tools**: 2000-5000 gold
- **Master Tools**: 10000-25000 gold

#### **5. House Upgrades** (Nâng cấp nhà)
- **Kitchen**: 10000 gold + 450 wood
- **Bedroom**: 50000 gold + 1000 wood
- **Cellar**: 100000 gold + 2000 wood

### Economy Progression (Tiến trình kinh tế)

#### **Early Game (Ngày 1-14)**
- **Daily Income**: 100-500 gold
- **Focus**: Trồng cây ngắn ngày, foraging
- **Goal**: Kiếm đủ để mua động vật đầu tiên

#### **Mid Game (Ngày 15-56)**
- **Daily Income**: 500-2000 gold
- **Focus**: Cân bằng trồng trọt và chăn nuôi
- **Goal**: Xây dựng công trình, nâng cấp công cụ

#### **Late Game (Ngày 57+)**
- **Daily Income**: 2000-10000 gold
- **Focus**: Tối ưu trang trại, mở rộng
- **Goal**: Hoàn thành achievements, endgame content

---

## 🎮 ENGAGEMENT MECHANICS

### Daily Engagement (Tương tác hàng ngày)

#### **1. Daily Quests** (Nhiệm vụ hàng ngày)
- **Mục đích**: Cho player mục tiêu rõ ràng mỗi ngày
- **Ví dụ**:
  - "Thu hoạch 10 cây trồng" → Reward: 100 gold
  - "Cho động vật ăn" → Reward: 50 XP
  - "Bắt 5 cá" → Reward: 150 gold
- **Frequency**: 3-5 quests/ngày
- **Difficulty**: Dễ → Khó theo progression

#### **2. Streak System** (Hệ thống chuỗi)
- **Login Streak**: Đăng nhập liên tiếp → Bonus gold/XP
  - Day 1: +10% gold
  - Day 3: +20% gold
  - Day 7: +50% gold + rare item
  - Day 30: +100% gold + legendary item

#### **3. Random Events** (Sự kiện ngẫu nhiên)
- **Weather Events**: Mưa → Không cần tưới nước
- **Lucky Day**: Tăng drop rate, sell price
- **NPC Visits**: NPC đến trang trại → Tặng quà
- **Wild Animal**: Động vật hoang đến → Có thể bắt

### Weekly Engagement (Tương tác hàng tuần)

#### **1. Weekly Challenges** (Thử thách hàng tuần)
- **Mục đích**: Mục tiêu lớn hơn, reward tốt hơn
- **Ví dụ**:
  - "Thu hoạch 100 cây trồng" → Reward: 1000 gold + rare seed
  - "Kiếm 5000 gold" → Reward: 2000 gold + tool upgrade
  - "Hoàn thành 20 quests" → Reward: 500 XP + achievement

#### **2. Weekly Sales** (Giảm giá hàng tuần)
- **Seed Sale**: Giảm 20% giá hạt giống
- **Animal Sale**: Giảm 15% giá động vật
- **Tool Sale**: Giảm 25% giá công cụ

### Monthly Engagement (Tương tác hàng tháng)

#### **1. Seasonal Events** (Sự kiện theo mùa)
- **Spring Festival** (Day 13): Thi đấu trồng cây
- **Summer Fair** (Day 28): Hội chợ, trò chơi
- **Fall Harvest** (Day 16): Lễ hội thu hoạch
- **Winter Feast** (Day 25): Lễ hội mùa đông

#### **2. Monthly Leaderboard** (Bảng xếp hạng)
- **Top Farmers**: Top 10 người thu hoạch nhiều nhất
- **Top Earners**: Top 10 người kiếm nhiều gold nhất
- **Rewards**: Items đặc biệt cho top 3

---

## 📅 DAILY/WEEKLY/MONTHLY GOALS

### Daily Goals Template (Mẫu mục tiêu hàng ngày)

#### **Must-Do** (Bắt buộc)
1. ✅ Cho động vật ăn
2. ✅ Tưới nước cho cây (nếu cần)
3. ✅ Thu hoạch cây chín

#### **Should-Do** (Nên làm)
4. ⭐ Thu thập foraging items
5. ⭐ Câu cá ít nhất 5 lần
6. ⭐ Hoàn thành 1 daily quest

#### **Nice-to-Do** (Tốt nếu làm)
7. 💎 Tặng quà cho NPC
8. 💎 Khám phá khu vực mới
9. 💎 Xây dựng/trang trí trang trại

### Weekly Goals Template (Mẫu mục tiêu hàng tuần)

#### **Week 1 Goals**
- [ ] Thu hoạch 50 cây trồng
- [ ] Kiếm 1000 gold
- [ ] Hoàn thành 10 daily quests
- [ ] Mua động vật đầu tiên

#### **Week 2 Goals**
- [ ] Thu hoạch 100 cây trồng
- [ ] Kiếm 2500 gold
- [ ] Xây dựng Coop/Barn
- [ ] Đạt Level 5

### Monthly Goals Template (Mẫu mục tiêu hàng tháng)

#### **Month 1 Goals**
- [ ] Hoàn thành mùa đầu tiên
- [ ] Kiếm 10000 gold
- [ ] Xây dựng 2 công trình
- [ ] Đạt Level 10
- [ ] Hoàn thành Act 1 story

---

## 🎁 REWARDS & INCENTIVES

### Reward Types (Loại phần thưởng)

#### **1. Gold Rewards** (Phần thưởng vàng)
- **Small**: 50-200 gold (daily quests)
- **Medium**: 200-1000 gold (weekly challenges)
- **Large**: 1000-5000 gold (achievements, events)

#### **2. XP Rewards** (Phần thưởng kinh nghiệm)
- **Small**: 10-50 XP (daily actions)
- **Medium**: 50-200 XP (quests)
- **Large**: 200-1000 XP (achievements, milestones)

#### **3. Item Rewards** (Phần thưởng vật phẩm)
- **Seeds**: Rare seeds không bán được
- **Tools**: Công cụ đặc biệt
- **Decorations**: Đồ trang trí độc quyền
- **Consumables**: Items tăng stats tạm thời

#### **4. Unlock Rewards** (Phần thưởng mở khóa)
- **New Areas**: Khu vực mới
- **New Crops**: Cây trồng mới
- **New Animals**: Động vật mới
- **New Features**: Tính năng mới

### Reward Frequency (Tần suất phần thưởng)

#### **Immediate Rewards** (Phần thưởng tức thì)
- Mỗi hành động → Small reward
- Mục đích: Tạo cảm giác tiến bộ liên tục

#### **Short-term Rewards** (Phần thưởng ngắn hạn)
- Daily quests → Medium reward
- Mục đích: Khuyến khích chơi hàng ngày

#### **Long-term Rewards** (Phần thưởng dài hạn)
- Achievements → Large reward
- Mục đích: Mục tiêu lớn, cảm giác thành tựu

### Reward Balance (Cân bằng phần thưởng)

#### **Principle**: Rewards phải đủ hấp dẫn nhưng không làm game quá dễ

- **Too Small**: Player không có động lực
- **Too Large**: Game quá dễ, mất thử thách
- **Just Right**: Player cảm thấy được thưởng xứng đáng

---

## 🛠️ IMPLEMENTATION ROADMAP

### Phase 1: Core Loop (Tuần 1-2)

#### **Week 1: Foundation**
- [ ] Implement daily goals system
- [ ] Implement daily quests
- [ ] Balance economy (crop prices, animal prices)
- [ ] Test gameplay loop

#### **Week 2: Progression**
- [ ] Implement level system
- [ ] Implement skill levels
- [ ] Implement progression gates
- [ ] Test progression flow

### Phase 2: Engagement (Tuần 3-4)

#### **Week 3: Daily Engagement**
- [ ] Implement streak system
- [ ] Implement random events
- [ ] Implement daily quests UI
- [ ] Test daily engagement

#### **Week 4: Weekly/Monthly**
- [ ] Implement weekly challenges
- [ ] Implement seasonal events
- [ ] Implement achievement system
- [ ] Test long-term engagement

### Phase 3: Polish (Tuần 5-6)

#### **Week 5: Balance**
- [ ] Fine-tune economy
- [ ] Balance rewards
- [ ] Test difficulty curve
- [ ] Gather feedback

#### **Week 6: Content**
- [ ] Add more quests
- [ ] Add more achievements
- [ ] Add more events
- [ ] Final polish

---

## 📊 METRICS & BALANCING

### Key Metrics (Chỉ số quan trọng)

#### **1. Player Progression**
- **Time to First Harvest**: 5-10 phút
- **Time to First Animal**: 30-60 phút
- **Time to First Building**: 2-4 giờ
- **Time to Level 10**: 10-20 giờ

#### **2. Economy**
- **Daily Income Early Game**: 100-500 gold
- **Daily Income Mid Game**: 500-2000 gold
- **Daily Income Late Game**: 2000-10000 gold
- **ROI for Animals**: 12-16 ngày

#### **3. Engagement**
- **Daily Active Users**: Target 70%+
- **Average Session Time**: 30-60 phút
- **Retention Day 1**: Target 80%+
- **Retention Day 7**: Target 50%+

### Balancing Principles (Nguyên tắc cân bằng)

1. **Progressive Difficulty**: Game khó dần theo thời gian
2. **Meaningful Choices**: Mỗi quyết định đều có ý nghĩa
3. **Multiple Paths**: Nhiều cách để đạt mục tiêu
4. **Fair Rewards**: Phần thưởng xứng đáng với effort
5. **No Pay-to-Win**: Không có tính năng pay-to-win

---

## ✅ CHECKLIST HOÀN THIỆN GAMEPLAY

### Core Loop
- [ ] Daily loop hoạt động mượt mà
- [ ] Player hiểu rõ phải làm gì
- [ ] Có đủ content để chơi mỗi ngày
- [ ] Progression rõ ràng và công bằng

### Progression
- [ ] Level system hoạt động
- [ ] Skill levels có ý nghĩa
- [ ] Progression gates hợp lý
- [ ] Player cảm thấy tiến bộ

### Goals
- [ ] Có mục tiêu ngắn hạn rõ ràng
- [ ] Có mục tiêu dài hạn hấp dẫn
- [ ] Achievements đa dạng
- [ ] Rewards hấp dẫn

### Economy
- [ ] Giá cả cân bằng
- [ ] Income/Expense hợp lý
- [ ] Có đủ vàng để mua đồ cần thiết
- [ ] Không quá dễ hoặc quá khó kiếm tiền

### Engagement
- [ ] Daily quests hấp dẫn
- [ ] Weekly challenges thú vị
- [ ] Events đặc biệt
- [ ] Streak system khuyến khích chơi hàng ngày

---

## 🎯 KẾT LUẬN

Tài liệu này cung cấp framework hoàn chỉnh để thiết kế gameplay cho **Little Valley**. 

### Nguyên tắc quan trọng:
1. **Start Simple**: Bắt đầu với core loop đơn giản
2. **Iterate**: Test và điều chỉnh liên tục
3. **Balance**: Cân bằng giữa challenge và reward
4. **Engage**: Giữ player engaged với mục tiêu rõ ràng
5. **Progress**: Đảm bảo player luôn cảm thấy tiến bộ

### Bước tiếp theo:
1. Implement daily goals system
2. Balance economy
3. Test gameplay loop
4. Gather feedback
5. Iterate và cải thiện

**Chúc bạn thành công với Little Valley! 🌾🎮**

