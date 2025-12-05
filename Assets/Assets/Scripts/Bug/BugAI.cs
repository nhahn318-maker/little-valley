using UnityEngine;

public class BugAI : MonoBehaviour {
    [Header("Movement")]
    [Tooltip("Tốc độ di chuyển")]
    public float moveSpeed = 0.5f;
    
    [Tooltip("Khoảng cách di chuyển tối đa từ vị trí spawn")]
    public float moveDistance = 1.5f;
    
    [Tooltip("Cho phép di chuyển theo trục X (trái/phải)")]
    public bool allowHorizontalMovement = true;
    
    [Tooltip("Cho phép di chuyển theo trục Y (lên/xuống)")]
    public bool allowVerticalMovement = false;
    
    [Tooltip("Thời gian đứng yên trước khi di chuyển (giây)")]
    public Vector2 idleTimeRange = new Vector2(1f, 2f);
    
    [Tooltip("Thời gian di chuyển (giây)")]
    public Vector2 moveTimeRange = new Vector2(1.5f, 2.5f);

    [Header("Sprite Flipping")]
    [Tooltip("Flip khi đi trái (true) hoặc flip khi đi phải (false). Bug thường flip khi đi trái, Cricket thường flip khi đi phải.")]
    public bool flipWhenMovingLeft = true;
    
    [Tooltip("Flip sprite theo trục Y khi đi lên. Thường dùng cho sprite có hướng lên/xuống.")]
    public bool flipYWhenMovingUp = false;
    
    [Tooltip("Flip sprite theo trục Y khi đi xuống. Thường dùng cho sprite có hướng lên/xuống.")]
    public bool flipYWhenMovingDown = false;

    [Header("References")]
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 _spawnPosition;
    private Vector2 _currentDirection = Vector2.right; // Hướng di chuyển hiện tại
    private float _stateTimer;
    private bool _isMoving;
    private bool _isReturning; // Đang quay về vị trí spawn

    void Awake()
    {
        if (!body) body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.gravityScale = 0f;
            body.freezeRotation = true;
        }

        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        _spawnPosition = transform.position;
        SwitchState(false);
    }

    void Update()
    {
        _stateTimer -= Time.deltaTime;
        if (_stateTimer <= 0f)
        {
            if (_isMoving)
            {
                // Nếu đang di chuyển và chưa quay về, thì quay về
                if (!_isReturning)
                {
                    ReturnToSpawn();
                }
                else
                {
                    // Đã về đến spawn, đứng yên
                    SwitchState(false);
                }
            }
            else
            {
                // Đứng yên xong, bắt đầu di chuyển
                SwitchState(true);
            }
        }
    }

    void FixedUpdate()
    {
        if (!body) return;

        if (_isMoving)
        {
            Vector2 currentPos = body.position;
            float distanceFromSpawn = Vector2.Distance(currentPos, _spawnPosition);

            if (_isReturning)
            {
                // Đang quay về: di chuyển về spawn position
                Vector2 direction = (_spawnPosition - currentPos).normalized;
                
                // Chỉ cho phép di chuyển theo các trục được bật
                if (!allowHorizontalMovement) direction.x = 0f;
                if (!allowVerticalMovement) direction.y = 0f;
                
                // Normalize lại nếu có thay đổi
                if (direction.magnitude > 0.01f)
                    direction = direction.normalized;
                
                body.velocity = direction * moveSpeed;

                // Kiểm tra đã về đến spawn chưa (cho phép sai số nhỏ)
                if (distanceFromSpawn < 0.1f)
                {
                    body.position = _spawnPosition;
                    body.velocity = Vector2.zero;
                    _isMoving = false;
                    _isReturning = false;
                }
            }
            else
            {
                // Đang di chuyển ra xa: di chuyển theo hướng đã chọn
                Vector2 velocity = _currentDirection * moveSpeed;
                
                // Chỉ cho phép di chuyển theo các trục được bật
                if (!allowHorizontalMovement) velocity.x = 0f;
                if (!allowVerticalMovement) velocity.y = 0f;
                
                body.velocity = velocity;

                // Kiểm tra đã đi đủ xa chưa
                if (distanceFromSpawn >= moveDistance)
                {
                    // Đã đi đủ xa, bắt đầu quay về
                    ReturnToSpawn();
                }
            }

            // Flip sprite theo hướng di chuyển (có thể chỉnh trong Inspector)
            if (spriteRenderer)
            {
                // Flip theo trục X
                if (allowHorizontalMovement && Mathf.Abs(body.velocity.x) > 0.01f)
                {
                    if (flipWhenMovingLeft)
                    {
                        // Flip khi đi trái (như Bug)
                        spriteRenderer.flipX = body.velocity.x < 0;
                    }
                    else
                    {
                        // Flip khi đi phải (như Cricket)
                        spriteRenderer.flipX = body.velocity.x > 0;
                    }
                }
                
                // Flip theo trục Y (nếu cần)
                if (allowVerticalMovement && Mathf.Abs(body.velocity.y) > 0.01f)
                {
                    if (flipYWhenMovingUp && body.velocity.y > 0)
                    {
                        // Flip khi đi lên
                        spriteRenderer.flipY = true;
                    }
                    else if (flipYWhenMovingDown && body.velocity.y < 0)
                    {
                        // Flip khi đi xuống
                        spriteRenderer.flipY = true;
                    }
                    else if (!flipYWhenMovingUp && !flipYWhenMovingDown)
                    {
                        // Không flip Y nếu không có option nào được bật
                        spriteRenderer.flipY = false;
                    }
                }
            }
        }
        else
        {
            body.velocity = Vector2.zero;
        }
    }

    void SwitchState(bool move)
    {
        _isMoving = move;
        _isReturning = false;

        if (_isMoving)
        {
            // Random hướng di chuyển dựa trên các trục được phép
            Vector2 randomDirection = Vector2.zero;
            
            if (allowHorizontalMovement && allowVerticalMovement)
            {
                // Có thể di chuyển cả X và Y: random 1 trong 4 hướng
                int direction = Random.Range(0, 4);
                switch (direction)
                {
                    case 0: randomDirection = Vector2.right; break;   // Phải
                    case 1: randomDirection = Vector2.left; break;    // Trái
                    case 2: randomDirection = Vector2.up; break;    // Lên
                    case 3: randomDirection = Vector2.down; break;    // Xuống
                }
            }
            else if (allowHorizontalMovement)
            {
                // Chỉ di chuyển theo X: trái hoặc phải
                randomDirection = Random.value > 0.5f ? Vector2.right : Vector2.left;
            }
            else if (allowVerticalMovement)
            {
                // Chỉ di chuyển theo Y: lên hoặc xuống
                randomDirection = Random.value > 0.5f ? Vector2.up : Vector2.down;
            }
            else
            {
                // Không có trục nào được bật, dùng mặc định
                randomDirection = Vector2.right;
            }
            
            _currentDirection = randomDirection.normalized;
            _stateTimer = Random.Range(moveTimeRange.x, moveTimeRange.y);
        }
        else
        {
            _currentDirection = Vector2.zero;
            _stateTimer = Random.Range(idleTimeRange.x, idleTimeRange.y);
        }
    }

    void ReturnToSpawn()
    {
        _isReturning = true;
        // Không set timer ở đây, sẽ tự động dừng khi về đến spawn
    }
}