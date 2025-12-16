# 📊 Hướng Dẫn Setup Bảng Xếp Hạng (Leaderboard)

## 🎯 Tổng Quan

Hệ thống leaderboard này tự động cập nhật dựa trên **Gold (coin)** của players trên Firebase Realtime Database. Khi player có Gold thay đổi, hệ thống sẽ tự động sync lên leaderboard.

## 📁 Các File Đã Tạo

1. **LeaderboardEntry.cs** - Class lưu thông tin một entry trong leaderboard
2. **LeaderboardManager.cs** - Quản lý leaderboard trên Firebase
3. **LeaderboardEntryUI.cs** - UI component cho mỗi entry
4. **LeaderboardUI.cs** - UI Manager cho toàn bộ leaderboard panel

## 🔧 Bước 1: Setup Scripts trong Unity

### 1.1. Tạo LeaderboardManager GameObject

1. Trong scene chính (ví dụ: `MainMenu` hoặc `PlayScene`), tạo một GameObject mới:
   - **Tên**: `LeaderboardManager`
   - **Thêm component**: `LeaderboardManager` script

2. GameObject này sẽ tự động `DontDestroyOnLoad` để tồn tại qua các scene.

### 1.2. Kiểm Tra WalletPersistence

File `WalletPersistence.cs` đã được cập nhật để tự động sync leaderboard khi Gold thay đổi. Không cần làm gì thêm.

## 🎨 Bước 2: Tạo UI trong Unity Editor

### 2.1. Tạo Leaderboard Panel

1. Trong Canvas, tạo một **Panel** mới:
   - **Tên**: `LeaderboardPanel`
   - **Anchor**: Stretch-Stretch (full screen hoặc center)
   - **Background**: Có thể thêm Image với màu nền

### 2.2. Tạo Container cho Entries

1. Trong `LeaderboardPanel`, tạo một **Scroll View**:
   - **Tên**: `LeaderboardScrollView`
   - **Content** (bên trong ScrollView): Đặt tên là `LeaderboardContainer`
   - **Thêm component**: `Vertical Layout Group` vào `LeaderboardContainer`
     - Spacing: `5-10`
     - Child Alignment: `Upper Center`
     - Child Force Expand: Width = `true`, Height = `false`

2. **Scroll View Settings**:
   - Vertical Scrollbar: Có thể thêm Scrollbar nếu muốn
   - Movement Type: `Elastic` hoặc `Clamped`

### 2.3. Tạo Entry Prefab

1. Trong `LeaderboardContainer`, tạo một **GameObject** làm template:
   - **Tên**: `LeaderboardEntryPrefab`
   - **Layout**: Horizontal Layout Group hoặc Grid Layout
   - **Thêm component**: `LeaderboardEntryUI` script

2. **UI Elements trong Entry Prefab**:
   ```
   LeaderboardEntryPrefab
   ├── RankText (TextMeshProUGUI) - Hiển thị số thứ hạng (#1, #2, ...)
   ├── PlayerNameText (TextMeshProUGUI) - Tên player
   ├── GoldText (TextMeshProUGUI) - Số Gold
   └── BackgroundImage (Image) - Nền (optional, để highlight player hiện tại)
   ```

3. **Setup LeaderboardEntryUI**:
   - Kéo các TextMeshProUGUI vào các field tương ứng trong Inspector
   - Background Image (optional): Để highlight player hiện tại

4. **Optional - Rank Icons**:
   - Tạo 3 GameObject cho top 3 (🥇🥈🥉):
     - `Rank1Icon` (Image hoặc TextMeshProUGUI với emoji 🥇)
     - `Rank2Icon` (Image hoặc TextMeshProUGUI với emoji 🥈)
     - `Rank3Icon` (Image hoặc TextMeshProUGUI với emoji 🥉)
   - Kéo vào các field tương ứng trong `LeaderboardEntryUI`

5. **Lưu Prefab**:
   - Kéo `LeaderboardEntryPrefab` vào thư mục `Assets/Prefabs/` (hoặc thư mục Prefabs của bạn)
   - Xóa instance trong scene (chỉ giữ prefab)

### 2.4. Tạo Buttons và Controls

1. Trong `LeaderboardPanel`, tạo các buttons:
   - **CloseButton**: Button để đóng panel
   - **RefreshButton**: Button để refresh leaderboard (optional)

2. **Player Rank Display** (Optional):
   - Tạo một Panel nhỏ hiển thị rank của player hiện tại:
     - `PlayerRankPanel`
     - `PlayerRankText` - Hiển thị "#X"
     - `PlayerNameText` - Tên player
     - `PlayerGoldText` - Gold của player

### 2.5. Loading và Empty State (Optional)

1. **Loading Panel**:
   - Tạo `LoadingPanel` với TextMeshProUGUI: "Đang tải bảng xếp hạng..."
   - Ẩn mặc định

2. **Empty State Panel**:
   - Tạo `EmptyStatePanel` với TextMeshProUGUI: "Chưa có dữ liệu bảng xếp hạng"
   - Ẩn mặc định

## 🔗 Bước 3: Kết Nối UI với Scripts

1. Chọn `LeaderboardPanel` GameObject
2. Thêm component `LeaderboardUI` script
3. **Kéo các references vào Inspector**:
   - `Leaderboard Panel`: Kéo `LeaderboardPanel` vào
   - `Leaderboard Container`: Kéo `LeaderboardContainer` (content của ScrollView) vào
   - `Entry Prefab`: Kéo `LeaderboardEntryPrefab` từ Prefabs folder vào
   - `Close Button`: Kéo CloseButton vào
   - `Refresh Button`: Kéo RefreshButton vào (nếu có)
   - `Player Rank Panel`: Kéo PlayerRankPanel vào (nếu có)
   - `Player Rank Text`, `Player Gold Text`, `Player Name Text`: Kéo các TextMeshProUGUI tương ứng
   - `Loading Panel`, `Empty State Panel`: Kéo các panel tương ứng (nếu có)

4. **Settings**:
   - `Max Entries To Show`: 50 (hoặc số bạn muốn)
   - `Auto Refresh`: `true` (tự động refresh mỗi 30 giây)
   - `Refresh Interval`: 30 (giây)

## 🎮 Bước 4: Tạo Button Mở Leaderboard

1. Tạo một Button trong scene (ví dụ trong MainMenu):
   - **Tên**: `OpenLeaderboardButton`
   - **Text**: "Bảng Xếp Hạng" hoặc "Leaderboard"

2. **Setup Button**:
   ```csharp
   // Có thể tạo script đơn giản:
   public class OpenLeaderboardButton : MonoBehaviour
   {
       [SerializeField] private LeaderboardUI leaderboardUI;
       
       void Start()
       {
           GetComponent<Button>().onClick.AddListener(() => {
               if (leaderboardUI == null)
                   leaderboardUI = FindObjectOfType<LeaderboardUI>();
               leaderboardUI?.OpenLeaderboard();
           });
       }
   }
   ```

   Hoặc đơn giản hơn, trong Inspector của Button:
   - Kéo `LeaderboardPanel` (có LeaderboardUI component) vào
   - Chọn method: `LeaderboardUI.OpenLeaderboard()`

## 🔥 Bước 5: Setup Firebase Security Rules

Để leaderboard hoạt động, bạn cần cập nhật Firebase Realtime Database Rules:

1. Vào [Firebase Console](https://console.firebase.google.com/)
2. Chọn project `little-valley`
3. Vào **Realtime Database** > **Rules**

### Option 1: Rules Đơn Giản (Cho Development/Test)

Nếu bạn đang dùng rules đơn giản như này:
```json
{
  "rules": {
    ".read": true,
    ".write": true
  }
}
```
✅ **Leaderboard sẽ hoạt động ngay** - Không cần thay đổi gì!

⚠️ **Lưu ý**: Rules này cho phép ai cũng đọc/ghi dữ liệu, không an toàn cho production.

### Option 2: Rules Bảo Mật Hơn (Khuyến Nghị cho Production)

Nếu muốn bảo mật hơn, dùng rules này:
```json
{
  "rules": {
    "Users": {
      "$uid": {
        "profile": {
          ".read": "$uid === auth.uid || true",
          ".write": "$uid === auth.uid"
        }
      }
    },
    "Leaderboard": {
      ".read": true,
      "$userId": {
        ".write": "$userId === auth.uid || !data.exists()"
      }
    }
  }
}
```

**Giải thích**:
- `Users/$uid/profile/.read`: User có thể đọc profile của mình, hoặc public (nếu cần)
- `Users/$uid/profile/.write`: Chỉ user đó mới có thể ghi profile của mình
- `Leaderboard/.read: true` - Mọi người có thể đọc leaderboard (cần thiết để hiển thị)
- `Leaderboard/$userId/.write` - Chỉ user đó mới có thể ghi entry của mình (hoặc tạo mới nếu chưa có)

**Lưu ý**: Với rules hiện tại của bạn (read/write = true), leaderboard đã hoạt động được rồi. Chỉ cần nâng cấp rules khi deploy production.

## ✅ Bước 6: Test

1. **Chạy game và test**:
   - Đăng nhập với Firebase
   - Kiểm tra xem `LeaderboardManager` có được tạo trong scene không
   - Thay đổi Gold (mua/bán gì đó)
   - Mở Leaderboard panel
   - Kiểm tra xem entry của bạn có xuất hiện không

2. **Test với nhiều players**:
   - Tạo nhiều account test
   - Mỗi account có Gold khác nhau
   - Kiểm tra xem leaderboard có sort đúng không

## 📊 Cấu Trúc Dữ Liệu trên Firebase

Sau khi setup, dữ liệu trên Firebase sẽ có cấu trúc:

```
Firebase Realtime Database
├── Users
│   └── {userId}
│       └── profile
│           ├── Name: "Player Name"
│           ├── Gold: 1000
│           └── Diamond: 50
└── Leaderboard
    └── {userId}
        ├── userId: "{userId}"
        ├── playerName: "Player Name"
        ├── gold: 1000
        └── timestamp: 1234567890
```

## 🎨 Tùy Chỉnh UI (Optional)

### Thêm Icons cho Top 3:
- Sử dụng emoji: 🥇 🥈 🥉
- Hoặc import sprite icons
- Setup trong `LeaderboardEntryUI` component

### Highlight Player Hiện Tại:
- `LeaderboardEntryUI` tự động highlight entry của player hiện tại
- Có thể tùy chỉnh màu trong Inspector: `Current Player Color`

### Format Gold:
- Gold được format với dấu phẩy (1,000 thay vì 1000)
- Có thể tùy chỉnh trong `LeaderboardEntryUI.Setup()`

## 🐛 Troubleshooting

### Leaderboard không hiển thị:
1. Kiểm tra `LeaderboardManager` có trong scene không
2. Kiểm tra Firebase connection
3. Kiểm tra Firebase Rules
4. Xem Console logs để debug

### Entry không cập nhật:
1. Kiểm tra `WalletPersistence` có gọi `LeaderboardManager.Instance.UpdatePlayerEntry()` không
2. Kiểm tra Firebase Rules cho phép write không
3. Kiểm tra user đã đăng nhập chưa

### UI không hiển thị đúng:
1. Kiểm tra Entry Prefab có `LeaderboardEntryUI` component không
2. Kiểm tra các TextMeshProUGUI references đã được gán đúng chưa
3. Kiểm tra Layout Groups (Vertical/Horizontal) đã setup đúng chưa

## 📝 Notes

- Leaderboard tự động cập nhật khi Gold thay đổi (qua `WalletPersistence`)
- Có thể refresh thủ công bằng button hoặc tự động mỗi 30 giây
- Leaderboard được sort theo Gold giảm dần
- Chỉ hiển thị top 50 (có thể tùy chỉnh)

## 🚀 Nâng Cấp (Future)

Có thể mở rộng thêm:
- Pagination (phân trang)
- Filter theo thời gian (daily, weekly, all-time)
- Multiple leaderboards (theo server, region, etc.)
- Rewards cho top players
- Real-time updates (dùng Firebase ValueChanged event)

---

**Chúc bạn setup thành công! 🎉**

