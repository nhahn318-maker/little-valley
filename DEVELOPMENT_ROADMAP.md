# Development Roadmap - Little Valley
## Lộ trình phát triển game theo thứ tự ưu tiên

---

## 🎯 PHASE 1: HOÀN THIỆN CORE GAMEPLAY (Tuần 1-2)

### ✅ Đã có sẵn:
- [x] Farming system (trồng trọt)
- [x] Animal system (gà, bò)
- [x] Fishing system
- [x] Tree system (chặt cây)
- [x] Building system (Coop, Barn)
- [x] Shop system (mua/bán)
- [x] Day/Night & Season system
- [x] Inventory system

### 🔨 Cần làm NGAY (Tuần 1):

#### **1.1. Kiểm tra & Fix Bugs (Ngày 1-2)**
**Mục tiêu**: Đảm bảo tất cả tính năng hiện có hoạt động ổn định

- [ ] **Test toàn bộ gameplay loop**:
  - [ ] Trồng trọt: Cuốc đất → Gieo hạt → Tưới nước → Thu hoạch
  - [ ] Chăn nuôi: Mua gà/bò → Cho ăn → Thu sản phẩm
  - [ ] Câu cá: Minigame hoạt động đúng
  - [ ] Chặt cây: Lấy gỗ, cây mọc lại
  - [ ] Xây dựng: Đặt Coop/Barn
  - [ ] Mua/bán: Shop hoạt động đúng

- [ ] **Fix các bugs phát hiện**:
  - [ ] Lưu ý các lỗi trong Console
  - [ ] Fix lỗi gameplay
  - [ ] Fix lỗi UI/UX

**Thời gian**: 1-2 ngày

---

#### **1.2. Cải thiện Map hiện tại (Ngày 3-5)**
**Mục tiêu**: Tạo map đẹp, dễ điều hướng, có đủ khu vực cần thiết

**Các khu vực cần có**:
- [ ] **Farm Area** (Trang trại):
  - [ ] Khu vực trồng trọt (8x8 plots, có thể mở rộng)
  - [ ] Khu vực động vật (chỗ đặt Coop/Barn)
  - [ ] Nhà của player (spawn point)
  - [ ] Đường đi giữa các khu vực

- [ ] **Village Area** (Làng):
  - [ ] Seed Shop (NPC bán hạt giống)
  - [ ] Animal Shop (NPC bán động vật)
  - [ ] Town Square (khu vực trung tâm)
  - [ ] Đường đi giữa các shop

- [ ] **Forest Area** (Rừng):
  - [ ] Nhiều cây để chặt
  - [ ] Small trees (lớn lên)
  - [ ] Đường đi vào rừng

- [ ] **Lake Area** (Hồ):
  - [ ] Hồ nước (fishing spots)
  - [ ] Dock (điểm vào)
  - [ ] Đường đi đến hồ

**Cách làm**:
1. Mở `PlayScene.unity`
2. Sử dụng Tilemap để vẽ map
3. Đặt các NPCs, shops vào đúng vị trí
4. Test di chuyển giữa các khu vực

**Thời gian**: 2-3 ngày

---

#### **1.3. Setup NPCs cơ bản (Ngày 6-7)**
**Mục tiêu**: Có NPCs đứng ở đúng vị trí, có thể tương tác

**NPCs cần setup**:
- [ ] **Mayor (Thị trưởng)**:
  - [ ] Sprite/Visual
  - [ ] Vị trí: Town Square hoặc Mayor's House
  - [ ] Tạm thời chỉ cần đứng đó (chưa cần dialogue)

- [ ] **Seed Seller**:
  - [ ] Sprite/Visual
  - [ ] Vị trí: Seed Shop
  - [ ] Đã có shop system, chỉ cần đảm bảo hoạt động

- [ ] **Animal Shop Owner**:
  - [ ] Sprite/Visual
  - [ ] Vị trí: Animal Shop
  - [ ] Đã có shop system, chỉ cần đảm bảo hoạt động

**Cách làm**:
1. Tạo GameObject cho mỗi NPC
2. Thêm SpriteRenderer với sprite của NPC
3. Thêm Collider2D (trigger) để player có thể tương tác
4. Đặt vào đúng vị trí trong map

**Thời gian**: 1-2 ngày

---

### 📋 Checklist Phase 1:
- [ ] Tất cả gameplay systems hoạt động ổn định
- [ ] Map có đủ 4 khu vực chính (Farm, Village, Forest, Lake)
- [ ] NPCs được đặt đúng vị trí
- [ ] Player có thể di chuyển giữa các khu vực
- [ ] Game có thể chơi được từ đầu đến cuối (trồng trọt → thu hoạch → bán → mua)

**Kết quả mong đợi**: Game có thể chơi được, có gameplay loop cơ bản hoàn chỉnh

---

## 🎨 PHASE 2: THÊM CONTENT & POLISH (Tuần 3-4)

### 🔨 Cần làm (Tuần 3-4):

#### **2.1. Dialogue System cơ bản (Ngày 8-10)**
**Mục tiêu**: NPCs có thể nói chuyện với player

**Tính năng cần có**:
- [ ] **Dialogue UI**:
  - [ ] Panel hiển thị dialogue
  - [ ] Text hiển thị câu nói
  - [ ] Nút "Next" để tiếp tục
  - [ ] Nút "Close" để đóng

- [ ] **Dialogue System**:
  - [ ] Script `DialogueSystem.cs` quản lý dialogue
  - [ ] Script `NPC.cs` chứa dialogue data
  - [ ] ScriptableObject `DialogueData.cs` chứa câu nói

- [ ] **NPC Interaction**:
  - [ ] Click vào NPC → Mở dialogue
  - [ ] Hiển thị dialogue từ NPC
  - [ ] Có thể đóng dialogue

**Cách làm**:
1. Tạo Dialogue UI trong Canvas
2. Tạo script `DialogueSystem.cs`:
   ```csharp
   public class DialogueSystem : MonoBehaviour
   {
       public void ShowDialogue(string[] lines);
       public void CloseDialogue();
   }
   ```
3. Tạo script `NPC.cs`:
   ```csharp
   public class NPC : MonoBehaviour
   {
       public string[] dialogueLines;
       public void OnInteract();
   }
   ```
4. Thêm vào NPCs hiện có

**Thời gian**: 2-3 ngày

---

#### **2.2. Tutorial/Onboarding (Ngày 11-12)**
**Mục tiêu**: Hướng dẫn player cách chơi khi bắt đầu game

**Nội dung tutorial**:
- [ ] **Day 1 Tutorial**:
  - [ ] Chào mừng từ Mayor
  - [ ] Hướng dẫn di chuyển
  - [ ] Hướng dẫn trồng trọt (cuốc đất, gieo hạt, tưới nước)
  - [ ] Hướng dẫn mua hạt giống từ Seed Seller

- [ ] **Day 2-3 Tutorial**:
  - [ ] Hướng dẫn thu hoạch
  - [ ] Hướng dẫn bán sản phẩm
  - [ ] Hướng dẫn mua động vật (nếu có đủ tiền)

**Cách làm**:
1. Tạo script `TutorialManager.cs` quản lý tutorial
2. Tạo UI popup/tooltip hướng dẫn
3. Trigger tutorial khi player làm action lần đầu
4. Có thể skip tutorial

**Thời gian**: 1-2 ngày

---

#### **2.3. Visual Polish (Ngày 13-14)**
**Mục tiêu**: Game trông đẹp hơn, chuyên nghiệp hơn

**Cải thiện**:
- [ ] **Animations**:
  - [ ] Player walking animation mượt hơn
  - [ ] NPCs có idle animation
  - [ ] Crops có grow animation

- [ ] **Particles & Effects**:
  - [ ] Particle khi thu hoạch
  - [ ] Particle khi tưới nước
  - [ ] Particle khi chặt cây

- [ ] **UI Improvements**:
  - [ ] Inventory UI đẹp hơn
  - [ ] Shop UI đẹp hơn
  - [ ] Dialogue UI đẹp hơn
  - [ ] Thêm sound effects

**Thời gian**: 1-2 ngày

---

### 📋 Checklist Phase 2:
- [ ] NPCs có thể nói chuyện với player
- [ ] Có tutorial hướng dẫn chơi
- [ ] Game trông đẹp hơn, có animations
- [ ] UI/UX được cải thiện

**Kết quả mong đợi**: Game có content cơ bản, trông chuyên nghiệp hơn

---

## 📖 PHASE 3: STORY & QUESTS (Tuần 5-6)

### 🔨 Cần làm (Tuần 5-6):

#### **3.1. Quest System (Ngày 15-17)**
**Mục tiêu**: Hệ thống nhiệm vụ cơ bản

**Tính năng**:
- [ ] **Quest System**:
  - [ ] Script `Quest.cs` định nghĩa quest
  - [ ] Script `QuestManager.cs` quản lý quests
  - [ ] ScriptableObject `QuestData.cs` chứa quest data

- [ ] **Quest Types**:
  - [ ] Collect quest (thu thập items)
  - [ ] Plant quest (trồng cây)
  - [ ] Harvest quest (thu hoạch)
  - [ ] Talk quest (nói chuyện với NPC)

- [ ] **Quest UI**:
  - [ ] Quest log hiển thị quests hiện tại
  - [ ] Quest progress tracking
  - [ ] Quest completion notification

**Quests đầu tiên**:
- [ ] **Quest 1**: "Chào mừng đến Little Valley" (Talk to Mayor)
- [ ] **Quest 2**: "Trồng cây đầu tiên" (Plant 1 crop)
- [ ] **Quest 3**: "Thu hoạch đầu tiên" (Harvest 1 crop)
- [ ] **Quest 4**: "Kiếm tiền đầu tiên" (Earn 100 gold)

**Thời gian**: 2-3 ngày

---

#### **3.2. Story Content - Act 1 (Ngày 18-21)**
**Mục tiêu**: Implement cốt truyện Act 1 (Ngày 1-7)

**Nội dung**:
- [ ] **Day 1 - Arrival**:
  - [ ] Cutscene: Player đến Little Valley
  - [ ] Gặp Mayor tại trạm xe buýt
  - [ ] Mayor đưa đến trang trại
  - [ ] Dialogue: Mayor giới thiệu về thung lũng

- [ ] **Day 2-3 - Setup**:
  - [ ] Quest: Dọn dẹp trang trại (chặt 10 cỏ)
  - [ ] Quest: Gặp Seed Seller
  - [ ] Quest: Mua hạt giống đầu tiên

- [ ] **Day 4-7 - First Steps**:
  - [ ] Quest: Trồng cây đầu tiên
  - [ ] Quest: Tưới nước cho cây
  - [ ] Quest: Thu hoạch đầu tiên
  - [ ] Quest: Bán sản phẩm đầu tiên

**Cách làm**:
1. Tạo cutscene system (đơn giản: fade in/out, dialogue)
2. Tạo quests theo story
3. Trigger story events theo ngày
4. Test story flow

**Thời gian**: 3-4 ngày

---

### 📋 Checklist Phase 3:
- [ ] Quest system hoạt động
- [ ] Act 1 story được implement
- [ ] Player có thể hoàn thành Act 1
- [ ] Story flow mượt mà

**Kết quả mong đợi**: Game có cốt truyện, player có mục tiêu rõ ràng

---

## 🎉 PHASE 4: EVENTS & EXPANSION (Tuần 7-8)

### 🔨 Cần làm (Tuần 7-8):

#### **4.1. Events System (Ngày 22-24)**
**Mục tiêu**: Hệ thống sự kiện cơ bản

**Events đầu tiên**:
- [ ] **Spring Festival (Day 13)**:
  - [ ] NPCs tập trung tại Town Square
  - [ ] Dialogue đặc biệt
  - [ ] Có thể mua items đặc biệt

- [ ] **Birthday Events**:
  - [ ] NPCs có sinh nhật
  - [ ] Tặng quà → Tăng friendship

**Thời gian**: 2-3 ngày

---

#### **4.2. Content Expansion (Ngày 25-28)**
**Mục tiêu**: Thêm content mới

**Có thể thêm**:
- [ ] **More NPCs**:
  - [ ] Fisherman (Willy)
  - [ ] Blacksmith (Clint)
  - [ ] Carpenter (Robin)

- [ ] **More Buildings**:
  - [ ] Shed (kho)
  - [ ] Greenhouse (nhà kính)

- [ ] **More Features**:
  - [ ] Crafting system
  - [ ] Cooking system
  - [ ] Friendship system

**Thời gian**: 3-4 ngày

---

### 📋 Checklist Phase 4:
- [ ] Events system hoạt động
- [ ] Có ít nhất 1 event (Spring Festival)
- [ ] Thêm content mới (NPCs, buildings, features)

**Kết quả mong đợi**: Game có nhiều content hơn, có events

---

## 📝 TÓM TẮT LỘ TRÌNH

### Tuần 1-2: Core Gameplay
- Fix bugs, test gameplay
- Hoàn thiện map
- Setup NPCs cơ bản

### Tuần 3-4: Content & Polish
- Dialogue system
- Tutorial
- Visual polish

### Tuần 5-6: Story & Quests
- Quest system
- Act 1 story

### Tuần 7-8: Events & Expansion
- Events system
- Content expansion

---

## 🚀 BẮT ĐẦU NGAY

### Bước 1: Test Game hiện tại (Hôm nay)
1. Mở Unity
2. Chạy game
3. Test tất cả tính năng
4. Ghi chú các bugs, vấn đề
5. Fix các bugs quan trọng

### Bước 2: Vẽ Map (Ngày mai)
1. Mở `PlayScene.unity`
2. Vẽ Farm Area
3. Vẽ Village Area
4. Vẽ Forest Area
5. Vẽ Lake Area
6. Test di chuyển

### Bước 3: Setup NPCs (Ngày 3)
1. Tạo NPC GameObjects
2. Thêm sprites
3. Đặt vào đúng vị trí
4. Test tương tác

---

## 💡 LỜI KHUYÊN

1. **Start Small**: Bắt đầu với những thứ đơn giản nhất
2. **Test Often**: Test thường xuyên, fix bugs ngay
3. **Iterate**: Làm xong → Test → Sửa → Làm tiếp
4. **Don't Perfectionism**: Đừng cố làm hoàn hảo ngay, làm được trước đã
5. **Have Fun**: Tận hưởng quá trình tạo game!

---

## ✅ CHECKLIST TỔNG QUAN

### Phase 1 (Tuần 1-2):
- [ ] Gameplay hoạt động ổn định
- [ ] Map có đủ khu vực
- [ ] NPCs được setup

### Phase 2 (Tuần 3-4):
- [ ] Dialogue system
- [ ] Tutorial
- [ ] Visual polish

### Phase 3 (Tuần 5-6):
- [ ] Quest system
- [ ] Act 1 story

### Phase 4 (Tuần 7-8):
- [ ] Events system
- [ ] Content expansion

---

**Chúc bạn may mắn với dự án! 🎮🌾**


