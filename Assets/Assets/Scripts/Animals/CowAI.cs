using UnityEngine;

public class CowAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.2f;
    public Vector2 idleTimeRange = new Vector2(1f, 2.5f);
    public Vector2 moveTimeRange = new Vector2(1.5f, 3f);

    [Header("Area")]
    [Tooltip("Collider (thường là Tilemap Collider) xác định vùng di chuyển. Nếu bỏ trống sẽ dùng vị trí hiện tại làm tâm vùng 5x5.")]
    public Collider2D roamArea;

    [Header("References")]
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float flipThreshold = 0.05f;
    [SerializeField] private float verticalMovementThreshold = 0.1f; // Ngưỡng để xác định x ≈ 0

    private Vector2 _currentDir = Vector2.zero;
    private float _stateTimer;
    private bool _isMoving;
    private Vector3 _baseVisualScale = Vector3.one;
    private float _lastAbsX = 0f;
    private float _lastAbsY = 0f;
    private int _lastFlipXSign = 1; // 1 = không flip, -1 = flip

    void Awake()
    {
        if (!body) body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.gravityScale = 0f;
            body.freezeRotation = true;
        }

        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!visualRoot && animator) visualRoot = animator.transform;
        if (visualRoot) _baseVisualScale = visualRoot.localScale;
    }

    void OnEnable()
    {
        SwitchState(false);
    }

    void Update()
    {
        _stateTimer -= Time.deltaTime;
        if (_stateTimer <= 0f)
        {
            SwitchState(!_isMoving); // luân phiên đi / đứng
        }

        UpdateAnimator();
    }

    void FixedUpdate()
    {
        if (!body) return;

        if (_isMoving)
            body.velocity = _currentDir * moveSpeed;
        else
            body.velocity = Vector2.zero;
    }

    void SwitchState(bool move)
    {
        _isMoving = move;
        if (_isMoving)
        {
            _currentDir = GetRandomDirection();
            _stateTimer = Random.Range(moveTimeRange.x, moveTimeRange.y);
        }
        else
        {
            _currentDir = Vector2.zero;
            _stateTimer = Random.Range(idleTimeRange.x, idleTimeRange.y);
        }
    }

    Vector2 GetRandomDirection()
    {
        Vector2 pos = body ? body.position : (Vector2)transform.position;
        Vector2 target = pos;

        if (roamArea != null)
        {
            var b = roamArea.bounds;
            target = new Vector2(
                Random.Range(b.min.x, b.max.x),
                Random.Range(b.min.y, b.max.y));
        }
        else
        {
            target = pos + Random.insideUnitCircle * 2.5f;
        }

        Vector2 dir = target - pos;
        if (dir.sqrMagnitude < 0.01f)
            dir = Vector2.right;

        return dir.normalized;
    }

    void UpdateAnimator()
    {
        if (!animator) return;

        Vector2 velocity = _isMoving ? _currentDir * moveSpeed : Vector2.zero;
        
        // Logic animation:
        // - x = 0 và y dương → CowMoveUp (MoveY = 1, MoveX = 0)
        // - x = 0 và y âm → CowMoveDown (MoveY = -1, MoveX = 0)
        // - Các trường hợp còn lại → CowMoveSide (MoveX = velocity.x, MoveY = 0)
        
        float absX = Mathf.Abs(velocity.x);
        float absY = Mathf.Abs(velocity.y);
        
        if (absX < verticalMovementThreshold)
        {
            // X gần bằng 0, dùng animation lên/xuống
            if (velocity.y > flipThreshold)
            {
                // Lên
                animator.SetFloat("MoveX", 0f);
                animator.SetFloat("MoveY", 1f);
            }
            else if (velocity.y < -flipThreshold)
            {
                // Xuống
                animator.SetFloat("MoveX", 0f);
                animator.SetFloat("MoveY", -1f);
            }
            else
            {
                // Đứng yên
                animator.SetFloat("MoveX", 0f);
                animator.SetFloat("MoveY", 0f);
            }
        }
        else
        {
            // Các trường hợp khác, dùng animation ngang
            animator.SetFloat("MoveX", velocity.x);
            animator.SetFloat("MoveY", 0f);
        }
        
        animator.SetFloat("Speed", velocity.magnitude);

        HandleVisualFlip(velocity, absX, absY);
    }

    void HandleVisualFlip(Vector2 velocity, float absX, float absY)
    {
        if (!visualRoot) return;

        var scale = visualRoot.localScale;
        scale.x = Mathf.Abs(_baseVisualScale.x);
        scale.y = Mathf.Abs(_baseVisualScale.y);

        // Flip khi: |x| tăng HOẶC (|x| tăng VÀ |y| tăng)
        // Vì absXIncreased || (absXIncreased && absYIncreased) = absXIncreased
        // Nên chỉ cần kiểm tra |x| tăng
        bool absXIncreased = absX > _lastAbsX;
        bool absYIncreased = absY > _lastAbsY;
        bool shouldFlip = absXIncreased || (absXIncreased && absYIncreased); // Tương đương absXIncreased
        
        // Xác định hướng flip dựa trên hướng di chuyển ngang (đảo ngược)
        if (Mathf.Abs(velocity.x) > flipThreshold)
        {
            float direction = -Mathf.Sign(velocity.x); // Đảo ngược dấu
            
            // Flip khi: |x| tăng hoặc (|x| tăng và |y| tăng)
            if (shouldFlip)
            {
                scale.x = Mathf.Abs(_baseVisualScale.x) * direction;
                _lastFlipXSign = direction > 0 ? 1 : -1;
            }
            else
            {
                // Giữ nguyên hướng hiện tại nếu không thỏa điều kiện flip
                scale.x = Mathf.Abs(_baseVisualScale.x) * _lastFlipXSign;
            }
        }
        else
        {
            // Không di chuyển ngang, giữ nguyên hướng
            scale.x = Mathf.Abs(_baseVisualScale.x) * _lastFlipXSign;
        }

        // Cập nhật giá trị trước đó
        _lastAbsX = absX;
        _lastAbsY = absY;

        visualRoot.localScale = scale;
    }
}

