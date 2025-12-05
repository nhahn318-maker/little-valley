using UnityEngine;

public class SnailAI : MonoBehaviour
{
    [Header("Player Detection")]
    [Tooltip("Khoảng cách để snail thu mình vào vỏ (units)")]
    public float hideDistance = 2f;
    
    [Tooltip("Khoảng cách để snail thò ra lại (có thể lớn hơn hideDistance một chút để tránh flicker)")]
    public float showDistance = 2.5f;

    [Header("References")]
    [SerializeField] private Player player;
    [SerializeField] private Animator animator;
    [SerializeField] private string hideTriggerName = "Hide"; // Tên trigger trong Animator
    [SerializeField] private string showTriggerName = "Show"; // Tên trigger trong Animator

    [Header("Movement (Optional)")]
    [Tooltip("Nếu snail có BugAI để di chuyển, reference vào đây để dừng di chuyển khi thu mình")]
    [SerializeField] private BugAI bugAI;

    private bool _isHidden = false;
    private bool _wasInRange = false;

    void Awake()
    {
        if (!player) player = FindObjectOfType<Player>();
        if (!animator) animator = GetComponent<Animator>();
        if (!bugAI) bugAI = GetComponent<BugAI>();
    }

    void Update()
    {
        if (!player || !animator) return;

        CheckPlayerDistance();
    }

    private void CheckPlayerDistance()
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);
        bool playerInRange = distance <= hideDistance;
        bool playerFarEnough = distance >= showDistance;

        // Khi player đến gần và chưa thu mình
        if (playerInRange && !_isHidden)
        {
            HideInShell();
        }
        // Khi player đi xa và đang thu mình
        else if (playerFarEnough && _isHidden)
        {
            ShowFromShell();
        }

        _wasInRange = playerInRange;
    }

    private void HideInShell()
    {
        if (_isHidden) return;

        _isHidden = true;
        
        // Dừng di chuyển khi thu mình
        if (bugAI != null)
        {
            bugAI.enabled = false;
        }
        
        // Trigger animation thu mình vào vỏ
        if (!string.IsNullOrEmpty(hideTriggerName))
        {
            animator.SetTrigger(hideTriggerName);
        }
        else
        {
            // Fallback: dùng SetBool nếu không có trigger
            animator.SetBool("IsHidden", true);
        }

        Debug.Log($"[SnailAI] {gameObject.name} thu mình vào vỏ");
    }

    private void ShowFromShell()
    {
        if (!_isHidden) return;

        _isHidden = false;
        
        // Tiếp tục di chuyển khi thò ra
        if (bugAI != null)
        {
            bugAI.enabled = true;
        }
        
        // Trigger animation thò ra
        if (!string.IsNullOrEmpty(showTriggerName))
        {
            animator.SetTrigger(showTriggerName);
        }
        else
        {
            // Fallback: dùng SetBool nếu không có trigger
            animator.SetBool("IsHidden", false);
        }

        Debug.Log($"[SnailAI] {gameObject.name} thò ra từ vỏ");
    }

    // Optional: Gizmo để visualize detection range trong Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hideDistance);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, showDistance);
    }
}

