using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class FishingMinigame : MonoBehaviour
{
    [Header("Minigame Settings")]
    [SerializeField, Tooltip("Tốc độ tăng progress khi trong sweet spot (per second)")]
    private float progressIncreaseRate = 0.5f; // Tăng từ 0.3 → 0.5 (dễ hơn)
    
    [SerializeField, Tooltip("Tốc độ giảm progress khi ngoài sweet spot (per second)")]
    private float progressDecreaseRate = 0.05f; // Giảm từ 0.1 → 0.05 (chậm hơn nữa)
    
    [SerializeField, Tooltip("Tốc độ di chuyển của sweet spot (0-1 range per second)")]
    private float sweetSpotSpeed = 0.3f; // Giảm từ 0.5 → 0.3 (chậm hơn, dễ hơn)
    
    [SerializeField, Tooltip("Kích thước sweet spot (0-1, càng nhỏ càng khó)")]
    private float sweetSpotSize = 0.35f; // Tăng từ 0.2 → 0.35 (lớn hơn, dễ hơn)
    
    [SerializeField, Tooltip("Kích thước player indicator (0-1, normalized theo progress bar width). Nếu width = 220px và container = 500px thì set ~0.44")]
    private float playerIndicatorSize = 0.44f; // Tương ứng với width 220px trên container 500px
    
    [SerializeField, Tooltip("Thời gian tối đa để hoàn thành (giây). 0 = không giới hạn")]
    private float maxTime = 15f; // Tăng từ 10 → 15 (nhiều thời gian hơn)
    
    [SerializeField, Tooltip("Tốc độ di chuyển player indicator sang phải khi giữ chuột (per second)")]
    private float moveRightSpeed = 1.0f;
    
    [SerializeField, Tooltip("Tốc độ di chuyển player indicator sang trái khi thả chuột (per second)")]
    private float moveLeftSpeed = 0.8f; // Chậm hơn khi thả chuột
    
    [Header("Events")]
    [SerializeField] private UnityEvent onMinigameStart;
    [SerializeField] private UnityEvent onMinigameSuccess;
    [SerializeField] private UnityEvent onMinigameFail;
    [SerializeField] private UnityEvent onMinigameEnd;
    
    // Public properties để truy cập events từ bên ngoài
    public UnityEvent OnMinigameStart => onMinigameStart;
    public UnityEvent OnMinigameSuccess => onMinigameSuccess;
    public UnityEvent OnMinigameFail => onMinigameFail;
    public UnityEvent OnMinigameEnd => onMinigameEnd;
    
    private float currentProgress = 0f; // 0-1
    private float sweetSpotPosition = 0.5f; // 0-1, vị trí sweet spot
    private float playerPosition = 0.5f; // 0-1, vị trí player indicator
    private bool isActive = false;
    private bool isPaused = false;
    private float elapsedTime = 0f;
    private int sweetSpotDirection = 1; // 1 hoặc -1
    
    public float CurrentProgress => currentProgress;
    public float SweetSpotPosition => sweetSpotPosition;
    public float PlayerPosition => playerPosition;
    public bool IsActive => isActive;
    public float ElapsedTime => elapsedTime;
    public float RemainingTime => maxTime > 0 ? maxTime - elapsedTime : float.MaxValue;
    public float SweetSpotSize => sweetSpotSize;
    
    private void Update()
    {
        if (!isActive || isPaused)
            return;
        
        // Cập nhật thời gian
        if (maxTime > 0)
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= maxTime)
            {
                FailMinigame();
                return;
            }
        }
        
        // Di chuyển sweet spot
        UpdateSweetSpot();
        
        // Cập nhật player position từ input
        UpdatePlayerPosition();
        
        // Tính toán progress
        UpdateProgress();
        
        // Kiểm tra win/lose
        if (currentProgress >= 1f)
        {
            SuccessMinigame();
        }
        else if (currentProgress <= 0f)
        {
            FailMinigame();
        }
    }
    
    private void UpdateSweetSpot()
    {
        // Di chuyển sweet spot qua lại
        sweetSpotPosition += sweetSpotSpeed * sweetSpotDirection * Time.deltaTime;
        
        // Đảo hướng khi chạm biên
        if (sweetSpotPosition >= 1f)
        {
            sweetSpotPosition = 1f;
            sweetSpotDirection = -1;
        }
        else if (sweetSpotPosition <= 0f)
        {
            sweetSpotPosition = 0f;
            sweetSpotDirection = 1;
        }
    }
    
    private void UpdatePlayerPosition()
    {
        // Input từ chuột trái: giữ = di chuyển phải, thả = di chuyển trái
        float moveSpeed = 0f;
        if (Input.GetMouseButton(0)) // Giữ chuột trái
        {
            moveSpeed = moveRightSpeed; // Di chuyển sang phải
        }
        else // Thả chuột trái
        {
            moveSpeed = -moveLeftSpeed; // Di chuyển sang trái (chậm hơn)
        }
        
        // Cập nhật vị trí player
        playerPosition += moveSpeed * Time.deltaTime;
        playerPosition = Mathf.Clamp01(playerPosition);
    }
    
    private void UpdateProgress()
    {
        // Tính overlap giữa player indicator và sweet spot (tính đến width của cả 2)
        float playerLeft = playerPosition - playerIndicatorSize * 0.5f;
        float playerRight = playerPosition + playerIndicatorSize * 0.5f;
        float sweetSpotLeft = sweetSpotPosition - sweetSpotSize * 0.5f;
        float sweetSpotRight = sweetSpotPosition + sweetSpotSize * 0.5f;
        
        // Kiểm tra overlap: player indicator và sweet spot có giao nhau không
        bool inSweetSpot = playerRight >= sweetSpotLeft && playerLeft <= sweetSpotRight;
        
        if (inSweetSpot)
        {
            // Tăng progress khi trong sweet spot
            currentProgress += progressIncreaseRate * Time.deltaTime;
        }
        else
        {
            // Giảm progress khi ngoài sweet spot
            currentProgress -= progressDecreaseRate * Time.deltaTime;
        }
        
        currentProgress = Mathf.Clamp01(currentProgress);
    }
    
    public void StartMinigame()
    {
        if (isActive)
            return;
        
        isActive = true;
        isPaused = false;
        currentProgress = 0.5f; // Bắt đầu ở 50% để không thua ngay
        sweetSpotPosition = 0.5f;
        playerPosition = 0.5f;
        elapsedTime = 0f;
        sweetSpotDirection = Random.Range(0, 2) == 0 ? 1 : -1; // Random hướng ban đầu
        
        onMinigameStart?.Invoke();
        Debug.Log("[FishingMinigame] Minigame started with 50% progress!");
    }
    
    public void StopMinigame()
    {
        if (!isActive)
            return;
        
        isActive = false;
        onMinigameEnd?.Invoke();
        Debug.Log("[FishingMinigame] Minigame stopped.");
    }
    
    public void PauseMinigame()
    {
        isPaused = true;
    }
    
    public void ResumeMinigame()
    {
        isPaused = false;
    }
    
    private void SuccessMinigame()
    {
        if (!isActive)
            return;
        
        isActive = false;
        onMinigameSuccess?.Invoke();
        onMinigameEnd?.Invoke();
        Debug.Log("[FishingMinigame] ✅ Success! Fish caught!");
    }
    
    private void FailMinigame()
    {
        if (!isActive)
            return;
        
        isActive = false;
        onMinigameFail?.Invoke();
        onMinigameEnd?.Invoke();
        Debug.Log("[FishingMinigame] ❌ Failed! Fish escaped!");
    }
    
    /// <summary>
    /// Kiểm tra xem player có đang trong sweet spot không (tính đến width của player indicator)
    /// </summary>
    public bool IsInSweetSpot()
    {
        float playerLeft = playerPosition - playerIndicatorSize * 0.5f;
        float playerRight = playerPosition + playerIndicatorSize * 0.5f;
        float sweetSpotLeft = sweetSpotPosition - sweetSpotSize * 0.5f;
        float sweetSpotRight = sweetSpotPosition + sweetSpotSize * 0.5f;
        
        return playerRight >= sweetSpotLeft && playerLeft <= sweetSpotRight;
    }
}

