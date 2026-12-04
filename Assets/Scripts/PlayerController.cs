// Autorzy: Rynkiewicz Mikolaj 210890
//          Siebieranski Piotr 210895

using UnityEngine;

namespace Game {
    public class PlayerController : MonoBehaviour {
        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float jumpForce = 6.0f;
        [SerializeField] private LayerMask groundLayer;

        private const float RayLength = 1.5f;

        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Rigidbody2D rb2D;
        private Vector2 startPosition;
        private int lives = 3;

        private void Awake() {
            animator = GetComponent<Animator>();
            rb2D = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPosition = transform.position;
        }

        private void Update() {
            if (GameManager.instance.currentGameState != GameState.GAME) return;
            int direction = GetMoveDirection();
            bool isRunning = direction != 0;

            transform.Translate(direction * moveSpeed * Time.deltaTime, 0f, 0f, Space.World);

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
                Jump();

            Debug.DrawRay(transform.position, RayLength * Vector2.down, Color.white, 0.33f, false);

            animator.SetBool("isGrounded", IsGrounded());
            animator.SetBool("isRunning", isRunning);

            if (isRunning)
                spriteRenderer.flipX = direction < 0;
        }

        private int GetMoveDirection() {
            int direction = 0;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                direction -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                direction += 1;

            return direction;
        }

        private bool IsGrounded() {
            return Physics2D.Raycast(transform.position, Vector2.down, RayLength, groundLayer.value);
        }

        private void Jump() {
            if (IsGrounded()) {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                Debug.Log("Jumping");
            }
        }

        private void LoseLife() {
            lives--;
            Debug.LogFormat("Lost a life! Lives: {0}", lives);
            transform.position = startPosition;
            rb2D.linearVelocity = Vector2.zero;
            rb2D.angularVelocity = 0f;
        }

        private void OnTriggerEnter2D(Collider2D col) {
            if (col.CompareTag("Bonus")) {
                GameManager.instance.AddPoints(10);
                // Debug.Log("Bonus");
                col.gameObject.SetActive(false);
            } else if (col.CompareTag("Heart")) {
                lives++;
                Debug.LogFormat("Extra life! Lives: {0}", lives);
                col.gameObject.SetActive(false);
            } else if (col.CompareTag("Enemy")) {
                if (transform.position.y > col.transform.position.y)
                    Debug.Log("Killed an enemy");
                else
                    LoseLife();
            } else if (col.CompareTag("FallCollider")) {
                LoseLife();
            } else if (col.CompareTag("Finish")) {
                Debug.Log("Level completed!");
                GameManager.instance.LevelCompleted();
            }
        }
    }
}
