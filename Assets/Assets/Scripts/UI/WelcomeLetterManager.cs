using System;
using System.Collections;
using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;

/// <summary>
/// Quản lý lá thư chào mừng từ ông nội cho player mới
/// Hiển thị dialog khi player lần đầu đăng nhập
/// Sử dụng NotificationDialog để hiển thị
/// </summary>
public class WelcomeLetterManager : MonoBehaviour
{
    public static WelcomeLetterManager Instance { get; private set; }
    
    [Header("Letter Content - 3 Dialogs")]
    [Tooltip("Dialog 1: 2 dòng đầu")]
    [TextArea(2, 3)]
    [SerializeField] private string dialog1 = 
        "Chào cháu yêu,\n" +
        "Ông đã già rồi và không còn sức để chăm sóc nông trại này nữa.";
    
    [Tooltip("Dialog 2: 2 dòng giữa")]
    [TextArea(2, 3)]
    [SerializeField] private string dialog2 = 
        "Ông để lại cho cháu mảnh đất này cùng một số công cụ cơ bản.\n" +
        "Hãy tiếp quản và biến nó thành một trang trại tuyệt vời nhé!";
    
    [Tooltip("Dialog 3: 2 dòng cuối")]
    [TextArea(2, 3)]
    [SerializeField] private string dialog3 = 
        "Chúc cháu may mắn!\n" +
        "- Ông nội";
    
    private const string WELCOME_LETTER_READ_KEY = "WelcomeLetterRead";
    private bool isShowingDialogs = false;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        StartCoroutine(CoCheckAndShowWelcomeLetter());
    }
    
    /// <summary>
    /// Kiểm tra và hiển thị lá thư chào mừng nếu player mới
    /// </summary>
    private IEnumerator CoCheckAndShowWelcomeLetter()
    {
        // Chờ Firebase user sẵn sàng
        yield return new WaitUntil(() => LoadDataManager.firebaseUser != null);
        
        // Chờ một chút để đảm bảo game đã load xong
        yield return new WaitForSeconds(1f);
        
        // Kiểm tra xem đã đọc lá thư chưa
        bool letterRead = false;
        
        // Thử load từ Firebase trước
        yield return LoadWelcomeLetterStatusFromFirebase((read) => {
            letterRead = read;
        });
        
        // Nếu không có trên Firebase, check PlayerPrefs
        if (!letterRead)
        {
            letterRead = PlayerPrefs.GetInt(WELCOME_LETTER_READ_KEY, 0) == 1;
        }
        
        // Nếu chưa đọc, hiển thị lá thư
        if (!letterRead)
        {
            yield return new WaitForSeconds(0.5f); // Chờ thêm một chút để UI sẵn sàng
            ShowWelcomeLetter();
        }
        else
        {
            Debug.Log("[WelcomeLetterManager] Player đã đọc lá thư chào mừng, không hiển thị lại.");
        }
    }
    
    /// <summary>
    /// Load trạng thái đã đọc lá thư từ Firebase
    /// </summary>
    private IEnumerator LoadWelcomeLetterStatusFromFirebase(System.Action<bool> callback)
    {
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (string.IsNullOrEmpty(uid))
        {
            callback(false);
            yield break;
        }
        
        bool read = false;
        bool loaded = false;
        
        DatabaseReference reference = FirebaseDatabase.DefaultInstance.RootReference;
        reference.Child("Users").Child(uid).Child("welcomeLetterRead")
            .GetValueAsync().ContinueWithOnMainThread(task => {
                if (task.IsCompleted && !task.IsFaulted)
                {
                    DataSnapshot snapshot = task.Result;
                    if (snapshot.Exists)
                    {
                        read = Convert.ToBoolean(snapshot.Value);
                    }
                }
                loaded = true;
            });
        
        yield return new WaitUntil(() => loaded);
        callback(read);
    }
    
    /// <summary>
    /// Hiển thị lá thư chào mừng (3 dialog tuần tự)
    /// </summary>
    public void ShowWelcomeLetter()
    {
        if (NotificationDialog.Instance == null)
        {
            Debug.LogWarning("[WelcomeLetterManager] NotificationDialog.Instance is null!");
            return;
        }
        
        if (isShowingDialogs)
        {
            Debug.LogWarning("[WelcomeLetterManager] Đang hiển thị dialog, không hiển thị lại.");
            return;
        }
        
        StartCoroutine(ShowWelcomeLetterSequence());
    }
    
    /// <summary>
    /// Hiển thị 3 dialog tuần tự, mỗi dialog tự đóng sau 2 giây
    /// </summary>
    private IEnumerator ShowWelcomeLetterSequence()
    {
        isShowingDialogs = true;
        bool dialogClosed = false;
        
        // Dialog 1 - tự đóng sau 2 giây
        System.Action onDialog1Closed = () => { dialogClosed = true; };
        NotificationDialog.Instance.OnDialogClosed += onDialog1Closed;
        NotificationDialog.Instance.ShowMessage(dialog1, 2f); // 2 giây auto close
        
        // Chờ dialog 1 đóng
        yield return new WaitUntil(() => dialogClosed);
        NotificationDialog.Instance.OnDialogClosed -= onDialog1Closed;
        dialogClosed = false;
        
        // Chờ một chút trước khi hiển thị dialog tiếp theo
        yield return new WaitForSeconds(0.3f);
        
        // Dialog 2 - tự đóng sau 2 giây
        System.Action onDialog2Closed = () => { dialogClosed = true; };
        NotificationDialog.Instance.OnDialogClosed += onDialog2Closed;
        NotificationDialog.Instance.ShowMessage(dialog2, 2f); // 2 giây auto close
        
        // Chờ dialog 2 đóng
        yield return new WaitUntil(() => dialogClosed);
        NotificationDialog.Instance.OnDialogClosed -= onDialog2Closed;
        dialogClosed = false;
        
        // Chờ một chút trước khi hiển thị dialog cuối
        yield return new WaitForSeconds(0.3f);
        
        // Dialog 3 - tự đóng sau 2 giây, đánh dấu đã đọc khi đóng
        System.Action onDialog3Closed = () => {
            dialogClosed = true;
            MarkLetterAsRead();
        };
        NotificationDialog.Instance.OnDialogClosed += onDialog3Closed;
        NotificationDialog.Instance.ShowMessage(dialog3, 2f); // 2 giây auto close
        
        // Chờ dialog 3 đóng
        yield return new WaitUntil(() => dialogClosed);
        NotificationDialog.Instance.OnDialogClosed -= onDialog3Closed;
        
        isShowingDialogs = false;
    }
    
    /// <summary>
    /// Đánh dấu lá thư đã được đọc
    /// </summary>
    private void MarkLetterAsRead()
    {
        // Hủy đăng ký event
        if (NotificationDialog.Instance != null)
        {
            NotificationDialog.Instance.OnDialogClosed -= MarkLetterAsRead;
        }
        
        PlayerPrefs.SetInt(WELCOME_LETTER_READ_KEY, 1);
        PlayerPrefs.Save();
        
        // Lưu lên Firebase
        var uid = LoadDataManager.firebaseUser?.UserId;
        if (!string.IsNullOrEmpty(uid))
        {
            DatabaseReference reference = FirebaseDatabase.DefaultInstance.RootReference;
            reference.Child("Users").Child(uid).Child("welcomeLetterRead").SetValueAsync(true);
        }
        
        Debug.Log("[WelcomeLetterManager] Đã đánh dấu lá thư chào mừng đã đọc");
    }
    
    /// <summary>
    /// Kiểm tra xem player đã đọc lá thư chưa
    /// </summary>
    public bool HasReadWelcomeLetter()
    {
        return PlayerPrefs.GetInt(WELCOME_LETTER_READ_KEY, 0) == 1;
    }
}

