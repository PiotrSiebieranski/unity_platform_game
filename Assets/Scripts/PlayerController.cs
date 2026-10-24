// Autorzy: Rynkiewicz Mikolaj 210890
//          Siebieranski Piotr 210895

using UnityEngine;

namespace Game
{
    public class PlayerController : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [Header("Movement parameters")]
        [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float jumpForce= 6.0f;
        [SerializeField] private LayerMask groundLayer;

        const float rayLength = 1.5f;
        private Rigidbody2D rb2D;

        private void Awake()
        {
            rb2D = GetComponent<Rigidbody2D>();
        }
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                transform.Translate(-Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
                Jump();

            Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.white, 0.33f, false);
        }
        bool IsGrounded()
        {
            return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
        }
        
        void Jump()
        {
            if (IsGrounded()) rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            Debug.Log("jumping");
        }
    }
}