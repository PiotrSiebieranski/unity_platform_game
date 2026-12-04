// Autorzy: Rynkiewicz Mikolaj 210890
//          Siebieranski Piotr 210895

using UnityEngine;

namespace Game {
    public class PlayerController : MonoBehaviour {
        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float jumpForce = 6.0f;
        [SerializeField] private LayerMask groundLayer;
        private Animator animator;
        private bool isRunning = false;
        private SpriteRenderer spriteRenderer;

        const float rayLength = 1.5f;
        private Rigidbody2D rb2D;

        private void Awake() {
            animator = GetComponent<Animator>();
            rb2D = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() {}

        // Update is called once per frame
        void Update() {
            isRunning = false;
            var h = Input.GetAxisRaw("Horizontal");
            transform.Translate(h * moveSpeed * Time.deltaTime, 0f, 0f, Space.World);
            isRunning = (Mathf.Abs(h) > 1 / 100);

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
                Jump();

            Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.white, 0.33f, false);

            animator.SetBool("isGrounded", IsGrounded());
            animator.SetBool("isRunning", isRunning);

            spriteRenderer.flipX = h < 0;

            

           
        }

        bool IsGrounded() {
            return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
        }
        
        void Jump() {
            if (IsGrounded()) {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                Debug.Log("Jumping");
            }
        }
    }

}
