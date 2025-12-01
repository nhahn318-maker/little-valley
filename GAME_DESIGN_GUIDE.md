# Hướng Dẫn Thiết Kế Game: Little Valley
## Tài liệu Game Design cho Game Nông Trại

---

## 📋 MỤC LỤC

1. [Tổng Quan Game](#tổng-quan-game)
2. [Phân Tích Tính Năng Hiện Có](#phân-tích-tính-năng-hiện-có)
3. [Thiết Kế Cốt Truyện](#thiết-kế-cốt-truyện)
4. [Thiết Kế Map & Thế Giới](#thiết-kế-map--thế-giới)
5. [Hệ Thống Gameplay Loop](#hệ-thống-gameplay-loop)
6. [Gợi Ý Mở Rộng](#gợi-ý-mở-rộng)

---

## 🎮 TỔNG QUAN GAME

### Concept Core
**Little Valley** là một game nông trại 2D theo phong cách Stardew Valley, nơi người chơi:
- Kế thừa một trang trại hoang tàn từ ông bà
- Xây dựng lại trang trại từ đầu
- Trồng trọt, chăn nuôi, câu cá, khai thác tài nguyên
- Tương tác với NPCs và phát triển cộng đồng
- Khám phá bí mật của thung lũng

### Đối Tượng Người Chơi
- **Casual Gamers**: Muốn trải nghiệm thư giãn, không áp lực
- **Farming Sim Fans**: Yêu thích genre farming/life simulation
- **Completionists**: Thích thu thập, hoàn thành mọi thứ

---

## 🔍 PHÂN TÍCH TÍNH NĂNG HIỆN CÓ

### 1. **Hệ Thống Trồng Trọt (Farming System)**
#### Tính năng:
- **8 loại cây trồng**: Beetroot, Cabbage, Tomato, Watermelon, Strawberry, Grapes, Pumpkin, Grain
- **Hệ thống đất**: Ground → Grass → Soil → WetSoil → Planted
- **Các hành động**: Cuốc đất (Hoe), Gieo hạt (Plant), Tưới nước (Water), Thu hoạch (Harvest)
- **Hệ thống mùa**: Spring, Summer, Fall, Winter (28 ngày/mùa)
- **Cây trồng theo mùa**: Mỗi cây có mùa phù hợp để trồng

#### Gợi ý thiết kế:
- **Mùa xuân**: Beetroot, Cabbage, Strawberry (cây ngắn ngày)
- **Mùa hạ**: Tomato, Watermelon (cần nhiều nước)
- **Mùa thu**: Pumpkin, Grapes (cây dài ngày, giá trị cao)
- **Mùa đông**: Grain (cây chịu lạnh, thức ăn cho động vật)

### 2. **Hệ Thống Chăn Nuôi (Animal System)**
#### Tính năng:
- **Gà (Chicken)**: Đẻ trứng, cần Grain để nuôi
- **Bò (Cow)**: Cho sữa, cần thức ăn
- **Coop (Chuồng gà)**: Nơi ở cho gà, có thể nâng cấp
- **Barn (Chuồng bò)**: Nơi ở cho bò, có thể nâng cấp
- **Shop động vật**: Mua gà, bò, thức ăn

#### Gợi ý thiết kế:
- **Quan hệ động vật**: Gà đẻ trứng mỗi ngày nếu được cho ăn
- **Bò cho sữa**: Cần vắt sữa mỗi ngày
- **Hạnh phúc động vật**: Nếu không chăm sóc, động vật sẽ không sản xuất
- **Nâng cấp chuồng**: Tăng sức chứa, tự động cho ăn

### 3. **Hệ Thống Câu Cá (Fishing System)**
#### Tính năng:
- **Minigame câu cá**: Gameplay tương tác khi câu
- **Nhiều loại cá**: Mỗi loại có spawn rate khác nhau
- **Rarity system**: Cá hiếm, cá thường, cá phổ biến
- **Bán cá**: Có thể bán cá để kiếm tiền

#### Gợi ý thiết kế:
- **Cá theo mùa**: Một số cá chỉ xuất hiện vào mùa nhất định
- **Cá theo thời gian**: Cá ban ngày khác cá ban đêm
- **Cá theo thời tiết**: Mưa có cá đặc biệt
- **Achievement**: Bắt được tất cả loại cá

### 4. **Hệ Thống Cây Cối (Tree System)**
#### Tính năng:
- **Chặt cây**: Lấy gỗ để xây dựng
- **Cây mọc lại**: Stump lớn lên thành cây sau 3 ngày
- **Small tree**: Cây con lớn lên thành cây lớn
- **Cây theo mùa**: Cây thay đổi theo mùa (Spring, Summer, Fall, Winter)

#### Gợi ý thiết kế:
- **Gỗ là tài nguyên quan trọng**: Cần để xây dựng, nâng cấp
- **Quản lý rừng**: Không chặt hết cây, để lại một số để tái sinh
- **Cây ăn quả**: Có thể thêm cây táo, cam để thu hoạch quả

### 5. **Hệ Thống Xây Dựng (Building System)**
#### Tính năng:
- **Grid-based placement**: Đặt công trình theo grid
- **Coop & Barn**: Chuồng cho động vật
- **Building shop**: Mua công trình từ shop
- **Validation**: Kiểm tra vị trí hợp lệ trước khi xây

#### Gợi ý thiết kế:
- **Nhiều loại công trình**: Nhà kho, Nhà máy, Nhà kính, Vườn hoa
- **Nâng cấp công trình**: Tăng chức năng, sức chứa
- **Decoration**: Trang trí trang trại với đèn, hàng rào, đường đi

### 6. **Hệ Thống Shop & NPCs**
#### Tính năng:
- **Seed Seller**: Mua hạt giống, công cụ
- **Animal Shop**: Mua gà, bò, thức ăn
- **Sell items**: Bán sản phẩm để kiếm tiền
- **Wallet system**: Quản lý vàng

#### Gợi ý thiết kế:
- **Nhiều NPCs**: Mỗi NPC có tính cách, câu chuyện riêng
- **Quan hệ với NPCs**: Tặng quà, làm nhiệm vụ để tăng friendship
- **Events**: Sự kiện theo mùa, lễ hội
- **Marriage system**: Có thể kết hôn với NPCs

### 7. **Hệ Thống Ngày Đêm & Mùa**
#### Tính năng:
- **Day/Night cycle**: Chu kỳ ngày đêm
- **4 mùa**: Spring, Summer, Fall, Winter (28 ngày/mùa)
- **Weather system**: Thời tiết ảnh hưởng gameplay
- **Time management**: Quản lý thời gian trong ngày

#### Gợi ý thiết kế:
- **Mùa xuân**: Mưa nhiều, cây trồng phát triển nhanh
- **Mùa hạ**: Nắng nóng, cần tưới nước nhiều
- **Mùa thu**: Thu hoạch, chuẩn bị cho mùa đông
- **Mùa đông**: Không trồng được nhiều cây, tập trung vào chăn nuôi, khai thác

### 8. **Hệ Thống Inventory & Items**
#### Tính năng:
- **Inventory system**: Quản lý đồ vật
- **Item types**: Tools, Seeds, Crops, Resources, Food
- **Chest storage**: Lưu trữ đồ vật
- **Firebase persistence**: Lưu game data

#### Gợi ý thiết kế:
- **Crafting system**: Chế tạo đồ vật từ nguyên liệu
- **Cooking system**: Nấu ăn từ nguyên liệu
- **Quality system**: Sản phẩm có chất lượng khác nhau (Normal, Silver, Gold)

---

## 📖 THIẾT KẾ CỐT TRUYỆN

### Theme & Tone
- **Tone**: Ấm áp, thư giãn, có chút bí ẩn
- **Theme**: Tái sinh, kế thừa, cộng đồng, khám phá

### Cốt Truyện Chính

#### **ACT 1: Kế Thừa (Ngày 1-7)**
**Hook**: Người chơi nhận được thư từ luật sư, thông báo họ đã kế thừa trang trại của ông bà ở Little Valley.

**Setup**:
- Người chơi đến Little Valley bằng xe buýt
- Gặp Thị trưởng tại trạm xe buýt
- Thị trưởng đưa đến trang trại hoang tàn
- Trang trại đầy cỏ dại, đổ nát, nhưng vẫn có tiềm năng

**Mục tiêu**:
- Dọn dẹp trang trại (chặt cỏ, phá đá)
- Gặp các NPCs chính
- Nhận nhiệm vụ đầu tiên từ Thị trưởng

**NPCs quan trọng**:
- **Thị trưởng**: Hướng dẫn người chơi, đưa ra nhiệm vụ
- **Seed Seller**: Bán hạt giống, công cụ cơ bản
- **Animal Shop Owner**: Giới thiệu về chăn nuôi

#### **ACT 2: Xây Dựng (Ngày 8-56)**
**Development**: Người chơi bắt đầu xây dựng trang trại, khám phá thung lũng.

**Story beats**:
- **Tuần 2-3**: Thu hoạch vụ mùa đầu tiên, kiếm tiền
- **Tuần 4**: Mua động vật đầu tiên (gà hoặc bò)
- **Tuần 5-6**: Khám phá rừng, tìm tài nguyên
- **Tuần 7-8**: Xây dựng công trình đầu tiên (Coop hoặc Barn)

**Subplots**:
- **NPC Relationships**: Tặng quà, làm nhiệm vụ cho NPCs
- **Community Center**: Khôi phục Community Center (nếu có)
- **Mystery**: Phát hiện bí mật về ông bà, về thung lũng

**NPCs mới**:
- **Fisherman**: Dạy câu cá, bán dụng cụ câu
- **Blacksmith**: Nâng cấp công cụ
- **Carpenter**: Xây dựng công trình
- **Villagers**: Các cư dân khác trong làng

#### **ACT 3: Phát Triển (Ngày 57-112)**
**Climax**: Người chơi đã xây dựng được trang trại ổn định, bắt đầu khám phá sâu hơn.

**Story beats**:
- **Mùa 3-4**: Mở rộng trang trại, nâng cấp công trình
- **Events**: Tham gia lễ hội mùa (Spring Festival, Summer Fair, Fall Harvest, Winter Feast)
- **Mystery Resolution**: Khám phá bí mật về ông bà, về thung lũng
- **Endgame**: Hoàn thành mục tiêu cuối cùng (Community Center, Museum, v.v.)

**Subplots**:
- **Romance**: Phát triển mối quan hệ với NPC, có thể kết hôn
- **Achievements**: Hoàn thành các thành tựu
- **Collection**: Thu thập tất cả items, cá, artifacts

#### **ACT 4: Endgame (Ngày 113+)**
**Resolution**: Người chơi đã hoàn thành mục tiêu chính, nhưng game vẫn tiếp tục.

**Content**:
- **Free play**: Tiếp tục phát triển trang trại
- **New challenges**: Nhiệm vụ mới, thử thách mới
- **Expansions**: Mở rộng thế giới, thêm khu vực mới

### Nhân Vật Chính

#### **Player Character**
- **Background**: Người trẻ từ thành phố, mệt mỏi với cuộc sống đô thị
- **Motivation**: Tìm lại bình yên, kết nối với thiên nhiên
- **Arc**: Từ người xa lạ → thành viên cộng đồng → người bảo vệ thung lũng

#### **NPCs Chính**

1. **Thị trưởng (Mayor)**
   - **Tính cách**: Thân thiện, quan tâm cộng đồng
   - **Vai trò**: Hướng dẫn người chơi, đưa ra nhiệm vụ chính
   - **Story**: Lo lắng về sự suy tàn của thung lũng, hy vọng người chơi sẽ giúp khôi phục

2. **Seed Seller (Robin - nếu là nữ, hoặc tên khác)**
   - **Tính cách**: Nhiệt tình, am hiểu về nông nghiệp
   - **Vai trò**: Bán hạt giống, công cụ, tư vấn về trồng trọt
   - **Story**: Gia đình đã bán hạt giống nhiều đời, có bí mật về giống cây đặc biệt

3. **Animal Shop Owner (Marnie)**
   - **Tính cách**: Yêu động vật, ấm áp
   - **Vai trò**: Bán động vật, thức ăn, tư vấn về chăn nuôi
   - **Story**: Mất người thân, tìm thấy niềm an ủi trong việc chăm sóc động vật

4. **Fisherman (Willy)**
   - **Tính cách**: Độc lập, yêu biển
   - **Vai trò**: Dạy câu cá, bán dụng cụ câu
   - **Story**: Có bí mật về quái vật biển, hoặc kho báu dưới biển

5. **Blacksmith (Clint)**
   - **Tính cách**: Cẩn thận, tỉ mỉ
   - **Vai trò**: Nâng cấp công cụ, chế tạo
   - **Story**: Muốn tìm ra công thức chế tạo đặc biệt

6. **Carpenter (Robin - nếu là nữ)**
   - **Tính cách**: Sáng tạo, thực tế
   - **Vai trò**: Xây dựng công trình
   - **Story**: Muốn xây dựng công trình đặc biệt cho cộng đồng

### Bí Mật & Mystery

#### **Bí Mật 1: Ông Bà**
- **Setup**: Người chơi phát hiện nhật ký của ông bà
- **Reveal**: Ông bà đã từng là những nhà thám hiểm, khám phá bí mật của thung lũng
- **Resolution**: Người chơi tiếp tục công việc của ông bà, khám phá bí mật cuối cùng

#### **Bí Mật 2: Thung Lũng**
- **Setup**: Có những hiện tượng kỳ lạ trong thung lũng
- **Reveal**: Thung lũng có sức mạnh ma thuật, ảnh hưởng đến cây trồng, động vật
- **Resolution**: Người chơi học cách sử dụng sức mạnh này để cải thiện trang trại

#### **Bí Mật 3: Community Center**
- **Setup**: Community Center bị bỏ hoang
- **Reveal**: Cần khôi phục Community Center để mở khóa bí mật
- **Resolution**: Hoàn thành các bundle để khôi phục, mở khóa khu vực mới

### Events & Festivals

#### **Spring Festival (Ngày 13)**
- **Hoạt động**: Trưng bày sản phẩm, thi đấu trồng cây
- **Rewards**: Phần thưởng cho người thắng
- **Story**: Cơ hội gặp gỡ NPCs, tăng friendship

#### **Summer Fair (Ngày 28)**
- **Hoạt động**: Hội chợ, trò chơi, bán hàng
- **Rewards**: Items đặc biệt, công thức nấu ăn
- **Story**: Phát hiện bí mật về thung lũng

#### **Fall Harvest (Ngày 16)**
- **Hoạt động**: Thu hoạch, chia sẻ sản phẩm
- **Rewards**: Phần thưởng dựa trên sản phẩm đóng góp
- **Story**: Cảm ơn cộng đồng, tăng friendship với tất cả NPCs

#### **Winter Feast (Ngày 25)**
- **Hoạt động**: Lễ hội mùa đông, tặng quà
- **Rewards**: Items đặc biệt, recipes
- **Story**: Kết thúc năm, chuẩn bị cho năm mới

---

## 🗺️ THIẾT KẾ MAP & THẾ GIỚI

### Cấu Trúc Map Tổng Thể

```
┌─────────────────────────────────────────┐
│         NORTH (Forest/Mountain)         │
│  ┌───────────────────────────────────┐  │
│  │         FOREST AREA               │  │
│  │  - Trees (chặt lấy gỗ)           │  │
│  │  - Rocks (khai thác đá)           │  │
│  │  - Foraging items                 │  │
│  └───────────────────────────────────┘  │
│                                         │
│  ┌──────────┐  ┌──────────┐  ┌──────┐ │
│  │   FARM   │  │  VILLAGE  │  │ LAKE │ │
│  │  (Player)│  │  (NPCs)   │  │(Fish)│ │
│  └──────────┘  └──────────┘  └──────┘ │
│                                         │
│  ┌───────────────────────────────────┐ │
│  │         SOUTH (Beach/Mine)        │  │
│  │  - Beach (câu cá)                 │  │
│  │  - Mine (khai thác khoáng sản)    │  │
│  └───────────────────────────────────┘ │
└─────────────────────────────────────────┘
```

### Khu Vực 1: Trang Trại (Farm)

#### **Layout Gợi ý**:
```
┌─────────────────────────────────────┐
│  [House]  [Farm Area]  [Animal Area] │
│                                     │
│  [Crop Fields]                      │
│  - 8x8 plots                        │
│  - Có thể mở rộng                   │
│                                     │
│  [Buildings]                       │
│  - Coop (gà)                        │
│  - Barn (bò)                        │
│  - Shed (kho)                        │
│                                     │
│  [Decoration]                      │
│  - Fences                           │
│  - Paths                            │
│  - Trees                            │
└─────────────────────────────────────┘
```

#### **Thiết Kế Chi Tiết**:
- **Kích thước**: 40x30 cells (có thể mở rộng)
- **Khu vực trồng trọt**: 20x15 cells (có thể mở rộng)
- **Khu vực động vật**: 10x10 cells
- **Khu vực xây dựng**: 10x10 cells
- **Khu vực trang trí**: Toàn bộ trang trại

#### **Tiles**:
- **Ground**: Nền đất cơ bản
- **Grass**: Cỏ, có thể cuốc thành đất
- **Soil**: Đất đã cuốc, có thể trồng
- **WetSoil**: Đất đã tưới
- **Paths**: Đường đi (có thể đặt)

### Khu Vực 2: Làng (Village)

#### **Layout Gợi ý**:
```
┌─────────────────────────────────────┐
│  [Mayor's House]  [Community Center]│
│                                     │
│  [Seed Shop]  [Animal Shop]        │
│                                     │
│  [Blacksmith]  [Carpenter]         │
│                                     │
│  [NPC Houses]                      │
│  - House 1, 2, 3...                │
│                                     │
│  [Town Square]                     │
│  - Events, Festivals               │
└─────────────────────────────────────┘
```

#### **Thiết Kế Chi Tiết**:
- **Kích thước**: 50x40 cells
- **NPC Houses**: 5-8 nhà
- **Shops**: 4-5 cửa hàng
- **Community Center**: 1 tòa nhà lớn
- **Town Square**: Khu vực trung tâm cho events

#### **NPCs & Shops**:
1. **Mayor's House**: Nhiệm vụ chính
2. **Seed Shop**: Mua hạt giống, công cụ
3. **Animal Shop**: Mua động vật, thức ăn
4. **Blacksmith**: Nâng cấp công cụ
5. **Carpenter**: Xây dựng công trình
6. **General Store**: Mua/bán items
7. **NPC Houses**: Các cư dân khác

### Khu Vực 3: Rừng (Forest)

#### **Layout Gợi ý**:
```
┌─────────────────────────────────────┐
│  [Dense Forest]                     │
│  - Trees (nhiều loại)                │
│  - Small trees (lớn lên)             │
│  - Stumps (mọc lại)                  │
│                                     │
│  [Foraging Area]                    │
│  - Berries                          │
│  - Mushrooms                        │
│  - Flowers                          │
│                                     │
│  [Secret Area]                      │
│  - Unlock sau khi có tool đặc biệt  │
└─────────────────────────────────────┘
```

#### **Thiết Kế Chi Tiết**:
- **Kích thước**: 60x50 cells
- **Trees**: Nhiều loại cây, mật độ khác nhau
- **Foraging**: Items xuất hiện ngẫu nhiên
- **Secret Area**: Khu vực ẩn, cần tool đặc biệt để mở

#### **Resources**:
- **Wood**: Chặt cây
- **Sap**: Từ cây
- **Foraging items**: Berries, mushrooms, flowers

### Khu Vực 4: Hồ (Lake)

#### **Layout Gợi ý**:
```
┌─────────────────────────────────────┐
│  [Lake]                             │
│  - Fishing spots                    │
│  - Different fish by time/season    │
│                                     │
│  [Dock]                             │
│  - Access point                     │
│                                     │
│  [Beach Area]                       │
│  - Foraging (shells, etc.)          │
└─────────────────────────────────────┘
```

#### **Thiết Kế Chi Tiết**:
- **Kích thước**: 30x30 cells
- **Fishing spots**: 5-8 điểm câu cá
- **Beach**: Khu vực thu thập shells, seaweed
- **Dock**: Điểm vào chính

#### **Fishing**:
- **Fish by time**: Sáng, trưa, chiều, tối
- **Fish by season**: Mỗi mùa có cá đặc biệt
- **Fish by weather**: Mưa có cá đặc biệt
- **Rare fish**: Cá hiếm, khó bắt

### Khu Vực 5: Mỏ (Mine) - Tùy chọn

#### **Layout Gợi ý**:
```
┌─────────────────────────────────────┐
│  [Mine Entrance]                    │
│                                     │
│  [Level 1-10]                       │
│  - Rocks (đá, quặng)                │
│  - Monsters (nếu có)                │
│  - Chests (treasure)                │
│                                     │
│  [Deeper Levels]                    │
│  - Unlock sau khi đạt level nhất định│
└─────────────────────────────────────┘
```

#### **Thiết Kế Chi Tiết**:
- **Kích thước**: Procedural hoặc fixed
- **Levels**: 10-20 tầng
- **Resources**: Đá, quặng, gems
- **Monsters**: Nếu có combat system
- **Treasure**: Chests với items đặc biệt

### Nguyên Tắc Thiết Kế Map

#### **1. Flow & Navigation**
- **Clear paths**: Đường đi rõ ràng giữa các khu vực
- **Landmarks**: Điểm mốc dễ nhận biết
- **Warp points**: Điểm dịch chuyển nhanh (nếu có)

#### **2. Visual Hierarchy**
- **Foreground**: Player, NPCs, động vật
- **Midground**: Cây, công trình, items
- **Background**: Nền, bầu trời, xa

#### **3. Tile Layers**
- **Ground layer**: Nền đất
- **Grass layer**: Cỏ
- **Object layer**: Cây, đá, items
- **Building layer**: Công trình
- **Crop layer**: Cây trồng
- **UI layer**: UI elements

#### **4. Seasonal Variation**
- **Spring**: Xanh tươi, hoa nở
- **Summer**: Nắng vàng, cây xanh đậm
- **Fall**: Vàng, đỏ, lá rụng
- **Winter**: Trắng, tuyết, cây trụi lá

#### **5. Scale & Proportions**
- **Player**: 1x1 cell
- **Buildings**: 4x3 cells (Coop), 6x4 cells (Barn)
- **Trees**: 1x1 cell (small), 2x2 cells (big)
- **Crops**: 1x1 cell
- **Animals**: 1x1 cell

### Gợi Ý Vẽ Map

#### **Bước 1: Sketch Layout**
1. Vẽ phác thảo tổng thể trên giấy
2. Xác định kích thước từng khu vực
3. Xác định vị trí các điểm quan trọng

#### **Bước 2: Tile Placement**
1. **Ground tiles**: Đặt nền đất trước
2. **Grass tiles**: Thêm cỏ
3. **Paths**: Vẽ đường đi
4. **Objects**: Đặt cây, đá, items
5. **Buildings**: Đặt công trình
6. **Details**: Thêm chi tiết

#### **Bước 3: Seasonal Variants**
1. Tạo tiles cho từng mùa
2. Đảm bảo tiles khớp với nhau
3. Test visual trong game

#### **Bước 4: Polish**
1. Thêm shadows, highlights
2. Thêm animations (nếu có)
3. Test gameplay flow

---

## 🔄 HỆ THỐNG GAMEPLAY LOOP

### Daily Loop (Vòng Lặp Hàng Ngày)

```
1. Wake up (6:00 AM)
   ↓
2. Check animals (feed, collect products)
   ↓
3. Water crops (if needed)
   ↓
4. Plant/harvest crops
   ↓
5. Explore (forest, mine, fishing)
   ↓
6. Socialize (talk to NPCs, give gifts)
   ↓
7. Sell products (earn money)
   ↓
8. Buy items (seeds, tools, etc.)
   ↓
9. Build/upgrade (if have resources)
   ↓
10. Sleep (before 2:00 AM)
```

### Weekly Loop (Vòng Lặp Hàng Tuần)

```
Week 1: Setup
- Clear farm
- Plant first crops
- Meet NPCs

Week 2: First Harvest
- Harvest first crops
- Earn first money
- Buy tools

Week 3: Expansion
- Plant more crops
- Buy animals
- Build first building

Week 4: Optimization
- Optimize farm layout
- Upgrade tools
- Prepare for next season
```

### Seasonal Loop (Vòng Lặp Theo Mùa)

```
Spring (Days 1-28):
- Plant spring crops
- Prepare for summer
- Spring Festival

Summer (Days 29-56):
- Plant summer crops
- Water frequently
- Summer Fair

Fall (Days 57-84):
- Plant fall crops
- Harvest festival
- Prepare for winter

Winter (Days 85-112):
- Limited farming
- Focus on animals, mining, fishing
- Winter Feast
```

### Yearly Loop (Vòng Lặp Hàng Năm)

```
Year 1: Foundation
- Learn basics
- Build farm
- Meet NPCs

Year 2: Expansion
- Expand farm
- Upgrade buildings
- Deepen relationships

Year 3: Mastery
- Optimize everything
- Complete collections
- Achieve goals
```

---

## 💡 GỢI Ý MỞ RỘNG

### Tính Năng Có Thể Thêm

#### **1. Crafting System**
- **Crafting table**: Chế tạo items từ nguyên liệu
- **Recipes**: Công thức mở khóa khi tăng level
- **Quality**: Items có chất lượng khác nhau

#### **2. Cooking System**
- **Kitchen**: Nấu ăn từ nguyên liệu
- **Recipes**: Công thức từ NPCs, events
- **Buffs**: Thức ăn tăng stats tạm thời

#### **3. Relationship System**
- **Friendship**: Tăng bằng cách tặng quà, nói chuyện
- **Romance**: Phát triển mối quan hệ với NPCs
- **Marriage**: Kết hôn, có con

#### **4. Combat System** (Nếu có Mine)
- **Weapons**: Vũ khí để chiến đấu
- **Monsters**: Quái vật trong mỏ
- **Combat mechanics**: Đơn giản, dễ học

#### **5. Museum/Collection**
- **Artifacts**: Thu thập artifacts
- **Museum**: Trưng bày collection
- **Rewards**: Phần thưởng khi hoàn thành

#### **6. Achievements**
- **Achievement system**: Theo dõi thành tựu
- **Rewards**: Phần thưởng khi đạt achievement
- **Tracking**: Theo dõi tiến độ

#### **7. Multiplayer** (Tùy chọn)
- **Co-op**: Chơi cùng bạn bè
- **Shared farm**: Chia sẻ trang trại
- **Trading**: Trao đổi items

### Content Updates

#### **Update 1: New Crops**
- Thêm 5-10 loại cây trồng mới
- Cây trồng đặc biệt theo mùa
- Cây trồng lai tạo

#### **Update 2: New Animals**
- Thêm lợn, cừu, dê
- Động vật đặc biệt
- Pets (thú cưng)

#### **Update 3: New Areas**
- Mở rộng thế giới
- Khu vực mới (desert, island, v.v.)
- NPCs mới

#### **Update 4: New Buildings**
- Nhà kính (trồng cây mùa đông)
- Nhà máy (chế biến sản phẩm)
- Nhà kho lớn hơn

---

## 📝 CHECKLIST THIẾT KẾ

### Story
- [ ] Cốt truyện chính đã hoàn chỉnh
- [ ] NPCs có tính cách, câu chuyện riêng
- [ ] Events & Festivals được thiết kế
- [ ] Mystery & Secrets được setup

### Map
- [ ] Layout tổng thể đã vẽ
- [ ] Từng khu vực được thiết kế chi tiết
- [ ] Tiles cho từng mùa đã chuẩn bị
- [ ] Flow & Navigation được test

### Gameplay
- [ ] Daily loop được cân bằng
- [ ] Seasonal loop có ý nghĩa
- [ ] Progression rõ ràng
- [ ] Rewards hấp dẫn

### Content
- [ ] Đủ crops, animals, items
- [ ] Đủ NPCs, shops, buildings
- [ ] Đủ events, festivals
- [ ] Đủ secrets, mysteries

---

## 🎯 KẾT LUẬN

Tài liệu này cung cấp framework để thiết kế game **Little Valley**. Hãy sử dụng nó như một hướng dẫn, không phải quy tắc cứng nhắc. Điều chỉnh theo ý tưởng và tầm nhìn của bạn.

**Lưu ý quan trọng**:
- **Start small**: Bắt đầu với tính năng cốt lõi, mở rộng dần
- **Test early**: Test gameplay sớm và thường xuyên
- **Iterate**: Lặp lại, cải thiện dựa trên feedback
- **Have fun**: Tận hưởng quá trình tạo game!

Chúc bạn may mắn với dự án **Little Valley**! 🌾🐔🐄🎣

