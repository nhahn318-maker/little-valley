using UnityEngine;

public class ChickenAI : MonoBehaviour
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
    [SerializeField] private bool flipHorizontallyWhenMovingRight = true;
    [SerializeField] private bool flipVerticallyWhenMovingDown = false;
    [SerializeField] private float flipThreshold = 0.05f;
    [SerializeField] private bool rotateDownRightToFaceRight = false;
    [SerializeField] private float rotateThreshold = 0.05f;
    [Range(0f, 1f)]
    [SerializeField] private float shallowSlopeRatio = 0.5f;

    private Vector2 _currentDir = Vector2.zero;
    private float _stateTimer;
    private bool _isMoving;
    private Vector3 _baseVisualScale = Vector3.one;
    private int _lastFlipXSign = 0;
    private int _lastFlipYSign = 0;
    private Quaternion _baseVisualRotation = Quaternion.identity;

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
        if (visualRoot) _baseVisualRotation = visualRoot.localRotation;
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
        animator.SetFloat("MoveX", velocity.x);
        animator.SetFloat("MoveY", velocity.y);
        animator.SetFloat("Speed", velocity.magnitude);

        HandleVisualFlip(velocity);
        HandleRotationFacing(velocity);
    }

    void HandleVisualFlip(Vector2 velocity)
    {
        if (!visualRoot) return;

        var scale = visualRoot.localScale;
        scale.x = Mathf.Abs(_baseVisualScale.x);
        scale.y = Mathf.Abs(_baseVisualScale.y);

        // Xử lý trường hợp di chuyển x âm và y dương (trái + lên) -> dùng ChickenMoveUp và flip X
        // BlendTree sẽ tự động chọn animation "ChickenMoveUp" khi MoveY > 0
        // Đặt điều kiện này trước để có priority cao hơn
        if (velocity.x < -flipThreshold && velocity.y > flipThreshold)
        {
            scale.x = -Mathf.Abs(_baseVisualScale.x); // Flip theo chiều X để hiển thị đúng hướng
            if (_lastFlipXSign != -1)
            {
                //Debug.Log($"{name}: Flip X -> -1 (up-left, using ChickenMoveUp)", this);
                _lastFlipXSign = -1;
            }
        }
        else if (flipHorizontallyWhenMovingRight && Mathf.Abs(velocity.x) > flipThreshold)
        {
            float direction = Mathf.Sign(velocity.x);
            scale.x = Mathf.Abs(_baseVisualScale.x) * direction;
            int sign = direction > 0 ? 1 : -1;
            if (sign != _lastFlipXSign)
            {
                Debug.Log($"{name}: Flip X -> {direction}", this);
                _lastFlipXSign = sign;
            }
        }
        else if (flipVerticallyWhenMovingDown && velocity.y < -flipThreshold)
        {
            if (velocity.x > flipThreshold)
            {
                scale.y = -Mathf.Abs(_baseVisualScale.y); // xuống + lệch x dương -> flip vertical
                if (_lastFlipYSign != -1)
                {
                    Debug.Log($"{name}: Flip Y -> -1 (down-right)", this);
                    _lastFlipYSign = -1;
                }
            }
            else if (velocity.x < -flipThreshold)
            {
                scale.y = Mathf.Abs(_baseVisualScale.y);  // xuống + lệch x âm -> giữ hướng gốc
                if (_lastFlipYSign != 1)
                {
                    Debug.Log($"{name}: Flip Y -> +1 (down-left)", this);
                    _lastFlipYSign = 1;
                }
            }
        }
        else
        {
            // Reset về giá trị gốc nếu không có điều kiện nào thỏa mãn
            if (_lastFlipYSign != 0)
            {
                _lastFlipYSign = 0;
            }
        }

        visualRoot.localScale = scale;
    }

    void HandleRotationFacing(Vector2 velocity)
    {
        if (!visualRoot) return;
        if (!rotateDownRightToFaceRight)
        {
            visualRoot.localRotation = _baseVisualRotation;
            return;
        }

        bool downRight = velocity.x > rotateThreshold && velocity.y < -rotateThreshold;
        bool upLeft = velocity.x < -rotateThreshold && velocity.y > rotateThreshold;
        bool upLeftShallow = velocity.x < -rotateThreshold && velocity.y > 0f && velocity.y <= Mathf.Abs(velocity.x) * shallowSlopeRatio;
        bool rightish = velocity.x > rotateThreshold && Mathf.Abs(velocity.y) <= rotateThreshold;
        bool upRightShallow = velocity.x > rotateThreshold && velocity.y > 0f && velocity.y <= Mathf.Abs(velocity.x) * shallowSlopeRatio;

        if (downRight || upLeft || upLeftShallow || rightish || upRightShallow)
            visualRoot.localRotation = Quaternion.Euler(0f, 180f, 0f);
        else
            visualRoot.localRotation = _baseVisualRotation;
    }
}

