# Hướng Dẫn Setup Daily Quest System
## Hệ thống quest hàng ngày với hộp thư

---

## 📋 TỔNG QUAN

Hệ thống Daily Quest cho phép:
- ✅ Player nhận quest hàng ngày từ hộp thư
- ✅ Quest yêu cầu thu thập items
- ✅ Tự động cập nhật progress khi có items trong inventory
- ✅ Nộp quest để nhận tiền thưởng
- ✅ Tự động reset quest mỗi ngày

---

## 🏗️ CẤU TRÚC HỆ THỐNG

### Scripts đã tạo:
1. **QuestData** - ScriptableObject định nghĩa quest
2. **Quest** - Class chứa thông tin quest instance
3. **DailyQuestManager** - Quản lý quest hàng ngày
4. **MailboxInteractor** - Tương tác với hộp thư
5. **QuestUI** - UI hiển thị quest và nộp quest

---

## 🛠️ SETUP BƯỚC 1: Tạo Quest Data

### Bước 1.1: Tạo QuestData ScriptableObject

1. Trong Project window, right-click → `Create → Game → Quest Data`
2. Đặt tên: `QuestData_CollectTomato` (ví dụ)
3. Cấu hình trong Inspector:
   - **Quest Id**: `quest_collect_tomato_01` (unique ID)
   - **Quest Name**: `Thu thập Cà chua`
   - **Description**: `Thu thập 10 quả cà chua để hoàn thành quest`
   - **Required Item Name**: `Tomato` (phải khớp với ItemData.itemName!)
   - **Required Quantity**: `10`
   - **Gold Reward**: `500`
     - **Quest Type**: `CollectItems`

### Bước 1.2: Tạo thêm các QuestData khác

Tạo nhiều QuestData để có thể random:
- `QuestData_CollectCabbage` - Thu thập bắp cải
- `QuestData_CollectWatermelon` - Thu thập dưa hấu
- `QuestData_CollectFish` - Thu thập cá
- v.v.

**Lưu ý quan trọng:**
- **Required Item Name** phải khớp chính xác với `ItemData.itemName` trong game
- Kiểm tra tên item trong `ItemManager` hoặc `ItemData` assets

---

## 🛠️ SETUP BƯỚC 2: Setup DailyQuestManager

### Bước 2.1: Tạo GameObject DailyQuestManager

1. Trong Hierarchy, right-click → `Create Empty`
2. Đặt tên: `DailyQuestManager`
3. Add component: `Daily Quest Manager`

### Bước 2.2: Cấu hình DailyQuestManager

Trong Inspector:
- **Available Quests**: 
  - Size = số lượng quest bạn đã tạo
  - Kéo tất cả QuestData vào đây
- **Quests Per Day**: `1` (số quest mỗi ngày)
- **Player**: Kéo Player GameObject vào
- **Wallet**: Kéo Wallet GameObject vào

---

## 🛠️ SETUP BƯỚC 3: Tạo Hộp Thư (Mailbox)

### Bước 3.1: Tạo Mailbox GameObject

1. Trong Hierarchy, right-click → `Create Empty`
2. Đặt tên: `Mailbox`
3. Đặt vị trí: Trước nhà (theo yêu cầu)

### Bước 3.2: Thêm Sprite/Visual (Optional)

1. Add component: `Sprite Renderer`
2. Kéo sprite hộp thư vào
3. Hoặc tạo visual khác tùy ý

### Bước 3.3: Thêm Collider và MailboxInteractor

1. Add component: `Box Collider 2D`
   - ✅ **Is Trigger** = true
   - Size: (1, 1) hoặc lớn hơn tùy ý
2. Add component: `Mailbox Interactor`
3. Cấu hình MailboxInteractor:
   - **Interact Key**: `E` (hoặc phím khác)
   - **Interact Distance**: `2`
   - **Interact Hint**: GameObject hiển thị hint (optional)
   - **Quest UI Panel**: Sẽ setup ở bước sau
   - **Player**: Kéo Player GameObject vào
   - **Quest Manager**: Kéo DailyQuestManager vào

### Bước 3.4: Tạo Interact Hint (Optional)

1. Tạo UI Text hoặc GameObject với text
2. Text: `Nhấn E để mở hộp thư`
3. Gán vào **Interact Hint** trong MailboxInteractor

---

## 🛠️ SETUP BƯỚC 4: Tạo Quest UI

### Bước 4.1: Tạo Canvas (nếu chưa có)

1. Right-click trong Hierarchy → `UI → Canvas`
2. Đặt tên: `QuestCanvas`

### Bước 4.2: Tạo Quest UI Panel

1. Right-click trên Canvas → `UI → Panel`
2. Đặt tên: `QuestUIPanel`
3. Cấu hình Panel:
   - Size: (400, 500) hoặc tùy ý
   - Position: Center hoặc vị trí bạn muốn
   - Background: Có thể thêm Image với màu nền

### Bước 4.3: Thêm UI Elements

Trong QuestUIPanel, tạo các elements:  

#### 1. Quest Name Text
- Right-click QuestUIPanel → `UI → Text - TextMeshPro`
- Đặt tên: `QuestNameText`
- Font size: 24
- Alignment: Center

#### 2. Quest Description Text
- Right-click QuestUIPanel → `UI → Text - TextMeshPro`
- Đặt tên: `QuestDescriptionText`
- Font size: 16
- Alignment: Left
- Enable **Word Wrapping**

#### 3. Quest Progress Text
- Right-click QuestUIPanel → `UI → Text - TextMeshPro`
- Đặt tên: `QuestProgressText`
- Font size: 18
- Text: `0 / 10 Tomato`

#### 4. Gold Reward Text
- Right-click QuestUIPanel → `UI → Text - TextMeshPro`
- Đặt tên: `GoldRewardText`
- Font size: 20
- Color: Vàng
- Text: `500 Gold`

#### 5. Accept Quest Button (Button nhận quest)
- Right-click QuestUIPanel → `UI → Button - TextMeshPro`
- Đặt tên: `AcceptQuestButton`
- Text: `Nhận Quest`
- Position: Bottom (sẽ hiển thị khi chưa có quest)

#### 6. Turn In Button (Button nộp quest)
- Right-click QuestUIPanel → `UI → Button - TextMeshPro`
- Đặt tên: `TurnInButton`
- Text: `Nộp Quest`
- Position: Bottom (sẽ hiển thị khi đang có quest)
- Set active = false (mặc định ẩn, sẽ hiện khi có quest)

#### 7. Close Button
- Right-click QuestUIPanel → `UI → Button - TextMeshPro`
- Đặt tên: `CloseButton`
- Text: `Đóng`
- Position: Top Right (X)

#### 7. Status Indicators (Optional)
- Right-click QuestUIPanel → `UI → Image`
- Đặt tên: `CompletedIndicator`
- Color: Xanh lá (hoặc icon checkmark)
- Set active = false (mặc định)

- Right-click QuestUIPanel → `UI → Image`
- Đặt tên: `InProgressIndicator`
- Color: Vàng (hoặc icon clock)
- Set active = false (mặc định)

### Bước 4.4: Thêm QuestUI Component

1. Select QuestUIPanel
2. Add component: `Quest UI`
3. Gán các references:
   - **Quest Name Text**: Kéo QuestNameText vào
   - **Quest Description Text**: Kéo QuestDescriptionText vào
   - **Quest Progress Text**: Kéo QuestProgressText vào
   - **Gold Reward Text**: Kéo GoldRewardText vào
   - **Accept Quest Button**: Kéo AcceptQuestButton vào (button để nhận quest mới)
   - **Turn In Button**: Kéo TurnInButton vào (button để nộp quest)
   - **Close Button**: Kéo CloseButton vào
   - **Completed Indicator**: Kéo CompletedIndicator vào
   - **In Progress Indicator**: Kéo InProgressIndicator vào
   - **Quest Manager**: Kéo DailyQuestManager vào

### Bước 4.5: Gán Quest UI vào MailboxInteractor

1. Select Mailbox GameObject
2. Trong MailboxInteractor component:
   - **Quest UI Panel**: Kéo QuestUIPanel vào
3. Set QuestUIPanel **Active** = false (mặc định ẩn)

---

## ✅ CHECKLIST SETUP

### Quest Data:
- [ ] Đã tạo ít nhất 1 QuestData
- [ ] Required Item Name khớp với ItemData.itemName
- [ ] Quest Id là unique

### DailyQuestManager:
- [ ] GameObject có trong scene
- [ ] Available Quests đã được add đầy đủ
- [ ] Player và Wallet đã được assign

### Mailbox:
- [ ] Có Collider2D với Is Trigger = true
- [ ] Có MailboxInteractor component
- [ ] Player và QuestManager đã được assign
- [ ] Quest UI Panel đã được assign

### Quest UI:
- [ ] Canvas có trong scene
- [ ] QuestUIPanel có đầy đủ UI elements
- [ ] QuestUI component đã được add và config đúng
- [ ] Tất cả references đã được gán

---

## 🧪 TEST

### Test 1: Nhận Quest
1. Play game
2. Đi đến hộp thư
3. Nhấn E để mở
4. Kiểm tra: Quest UI hiển thị quest mới

### Test 2: Cập nhật Progress
1. Thu thập items theo yêu cầu quest
2. Mở lại hộp thư
3. Kiểm tra: Progress text đã cập nhật

### Test 3: Nộp Quest
1. Đảm bảo có đủ items trong inventory
2. Mở hộp thư
3. Nhấn "Nộp Quest"
4. Kiểm tra:
   - Items đã bị xóa khỏi inventory
   - Gold đã được cộng vào wallet
   - Quest status = TurnedIn

### Test 4: Quest Reset Hàng Ngày
1. Hoàn thành quest
2. Thay đổi ngày trong hệ thống (hoặc đợi đến ngày mai)
3. Mở lại hộp thư
4. Kiểm tra: Quest mới đã được giao

---

## 💡 LƯU Ý QUAN TRỌNG

1. **Item Name phải khớp chính xác**:
   - QuestData.requiredItemName = `Tomato`
   - ItemData.itemName = `Tomato` ✅

2. **Quest tự động cập nhật**:
   - Khi inventory thay đổi, quest progress tự động cập nhật
   - Không cần làm gì thêm

3. **Quest reset mỗi ngày**:
   - Dựa trên DateTime.Today
   - Có thể test bằng cách thay đổi ngày hệ thống

4. **Quest được lưu trong PlayerPrefs**:
   - Tự động lưu khi có thay đổi
   - Tự động load khi game start

---

## 🔧 TROUBLESHOOTING

### Quest không hiển thị?
- ✅ Kiểm tra DailyQuestManager có trong scene không
- ✅ Kiểm tra Available Quests đã được add chưa
- ✅ Kiểm tra Console logs

### Progress không cập nhật?
- ✅ Kiểm tra Item Name có khớp không
- ✅ Kiểm tra Player và Inventory đã được assign chưa
- ✅ Kiểm tra Console logs

### Không thể nộp quest?
- ✅ Kiểm tra có đủ items trong inventory không
- ✅ Kiểm tra Wallet đã được assign chưa
- ✅ Kiểm tra Console logs

### Quest không reset?
- ✅ Kiểm tra DateTime.Today có đúng không
- ✅ Kiểm tra PlayerPrefs có được lưu không

---

## 📝 VÍ DỤ QUEST DATA

### Quest 1: Thu thập Cà chua
- **Quest Id**: `quest_collect_tomato_01`
- **Quest Name**: `Thu thập Cà chua`
- **Description**: `Thu thập 10 quả cà chua để hoàn thành quest`
- **Required Item Name**: `Tomato`
- **Required Quantity**: `10`
- **Gold Reward**: `500`

### Quest 2: Thu thập Cá
- **Quest Id**: `quest_collect_fish_01`
- **Quest Name**: `Thu thập Cá`
- **Description**: `Bắt 5 con cá để hoàn thành quest`
- **Required Item Name**: `Salmon` (hoặc tên cá khác)
- **Required Quantity**: `5`
- **Gold Reward**: `300`

---

Chúc bạn setup thành công! 🎮

