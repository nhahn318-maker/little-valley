using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour {
    [SerializeField] private float speed = 0.5f;
    [SerializeField, Tooltip("Tốc độ nhân thêm khi di chuyển theo chuột ( < 1 để chậm hơn )")]
    private float mouseMoveSpeedMultiplier = 0.6f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;

    [Header("UI Panels")]
    [SerializeField] private GameObject inventoryBackground;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject shopCropPanel;
    [SerializeField] private GameObject shopBuildingPanel;
    [SerializeField] private GameObject shopAnimalPanel;
    [SerializeField] private GameObject chestPanel;
    [SerializeField] private RectTransform toolbarUIRoot;

    private Vector2 input;
    private Vector2 lastMoveDirection;
    private bool facingLeft = true;

    // Mouse movement
    private Vector2 targetPosition;
    private bool isMovingToMouse = false;

    public Vector2 LastMoveDirection => lastMoveDirection;
    private float inputLockedUntil = 0f;
    private bool keyboardInputThisFrame = false;

    void Update()
    {
        if (Time.unscaledTime < inputLockedUntil)
        {
            input = Vector2.zero;
            rb.velocity = Vector2.zero;
            HandleAnimation();
            return;
        }

        if (IsUIPanelOpen())
        {
            // Khi UI đang mở thì chặn toàn bộ input
            input = Vector2.zero;
            rb.velocity = Vector2.zero;
            HandleAnimation(); // vẫn update anim (nếu cần idle)
            return;
        }

        HandleMouseInput();
        HandleKeyboardInput();
        HandleOverridePriority();
        HandleMovementInput();
        HandleFlip();
        HandleAnimation();
    }

    private void OnValidate()
    {
        mouseMoveSpeedMultiplier = Mathf.Clamp(mouseMoveSpeedMultiplier, 0.05f, 1f);
    }

    public Vector2 Position => rb != null ? rb.position : (Vector2)transform.position;

    public void MoveToWorldPosition(Vector2 worldPosition)
    {
        targetPosition = worldPosition;
        isMovingToMouse = true;
    }

    private void FixedUpdate()
    {
        float appliedSpeed = speed;
        if (isMovingToMouse)
            appliedSpeed *= mouseMoveSpeedMultiplier;
        rb.velocity = input * appliedSpeed;
    }

    private bool IsUIPanelOpen()
    {
        return (inventoryBackground != null && inventoryBackground.activeSelf) ||
               (shopPanel != null && shopPanel.activeSelf) ||
               (shopCropPanel != null && shopCropPanel.activeSelf) ||
               (shopBuildingPanel != null && shopBuildingPanel.activeSelf) ||
               (shopAnimalPanel != null && shopAnimalPanel.activeSelf) ||
               (chestPanel != null && chestPanel.activeSelf);
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverToolbar())
            {
                Debug.Log("[PlayerMovement] Click bị chặn vì đang ở Toolbar.");
                CancelMouseMovement();
                return;
            }

            var cam = Camera.main;
            var screenPos = Input.mousePosition;
            if (cam != null)
                screenPos.z = Mathf.Abs(transform.position.z - cam.transform.position.z);
            else
                screenPos.z = 10f;

            Vector3 mouseWorld = cam != null ? cam.ScreenToWorldPoint(screenPos) : screenPos;
            targetPosition = new Vector2(mouseWorld.x, mouseWorld.y);
            isMovingToMouse = true;
        }
    }

    private void CancelMouseMovement()
    {
        isMovingToMouse = false;
        input = Vector2.zero;
        if (rb != null) rb.velocity = Vector2.zero;
        targetPosition = rb != null ? rb.position : targetPosition;
    }

    private static readonly List<RaycastResult> toolbarRaycastResults = new List<RaycastResult>();

    private bool IsPointerOverToolbar()
    {
        if (toolbarUIRoot != null && toolbarUIRoot.gameObject.activeInHierarchy)
        {
            var cam = GetCanvasCamera(toolbarUIRoot);
            bool insideRect = RectTransformUtility.RectangleContainsScreenPoint(toolbarUIRoot, Input.mousePosition, cam);
            if (insideRect)
            {
                Debug.Log("[PlayerMovement] Pointer nằm trong Toolbar Rect.");
                return true;
            }
        }

        if (EventSystem.current == null)
            return false;

        toolbarRaycastResults.Clear();
        var pointerData = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        EventSystem.current.RaycastAll(pointerData, toolbarRaycastResults);
        for (int i = 0; i < toolbarRaycastResults.Count; i++)
        {
            if (toolbarRaycastResults[i].gameObject.GetComponentInParent<Toolbar_UI>() != null)
            {
                Debug.Log("[PlayerMovement] Pointer raycast trúng Toolbar element: " + toolbarRaycastResults[i].gameObject.name);
                return true;
            }
        }
        return false;
    }

    private Camera GetCanvasCamera(RectTransform rect)
    {
        var canvas = rect.GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;
            if (canvas.worldCamera != null)
                return canvas.worldCamera;
        }
        return Camera.main;
    }

    private void HandleKeyboardInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(moveX) > 0.01f || Mathf.Abs(moveY) > 0.01f)
        {
            keyboardInputThisFrame = true;
            CancelMouseMovement();
            input.x = moveX;
            input.y = moveY;
            input.Normalize();
            if (input != Vector2.zero)
                lastMoveDirection = input;
        }
    }

    private void HandleOverridePriority()
    {
        if (isMovingToMouse && (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0))
        {
            isMovingToMouse = false;
        }
    }

    private void HandleMovementInput()
    {
        if (isMovingToMouse)
        {
            input = (targetPosition - rb.position).normalized;

            if (Vector2.Distance(rb.position, targetPosition) <= 0.05f)
            {
                lastMoveDirection = input;
                input = Vector2.zero;
                isMovingToMouse = false;
            }
        }
        else if (!keyboardInputThisFrame)
        {
            input = Vector2.zero;
        }

        keyboardInputThisFrame = false;
    }

    private void HandleFlip()
    {
        if (input.x > 0 && !facingLeft || input.x < 0 && facingLeft)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
            facingLeft = !facingLeft;
        }
    }

    private void HandleAnimation()
    {
        anim.SetFloat("MoveX", input.x);
        anim.SetFloat("MoveY", input.y);
        anim.SetFloat("MoveMagnitude", input.magnitude);
        anim.SetFloat("LastMoveX", lastMoveDirection.x);
        anim.SetFloat("LastMoveY", lastMoveDirection.y);
    }

    public void LockInput(float duration)
    {
        inputLockedUntil = Mathf.Max(inputLockedUntil, Time.unscaledTime + duration);
        input = Vector2.zero;
        rb.velocity = Vector2.zero;
        isMovingToMouse = false;
    }
}
