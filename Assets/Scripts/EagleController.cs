using System.Collections;
using UnityEngine;

namespace Game {

    public class EagleController : MonoBehaviour {
        [Range(0.1f, 17.0f)] [SerializeField] private float moveSpeed = 1.0f;
        [SerializeField] private float moveRange = 1.0f;
        [SerializeField] private bool spriteFacesRight = false;

        private Animator animator;
        private bool isDead = false;

        private float startPositionX;
        private bool isMovingRight = true;
        private SpriteRenderer spriteRenderer;

        private void Awake() {
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPositionX = transform.position.x;
        }

        private void Update() {
            if (isDead) return;

            float x = transform.position.x;

            if (isMovingRight) {
                if (x < startPositionX + moveRange)
                    MoveRight();
                else {
                    isMovingRight = false;
                    MoveLeft();
                }
            } else {
                if (x > startPositionX - moveRange)
                    MoveLeft();
                else {
                    isMovingRight = true;
                    MoveRight();
                }
            }

            spriteRenderer.flipX = isMovingRight != spriteFacesRight;
        }

        private void MoveRight() {
            transform.Translate(moveSpeed * Time.deltaTime, 0f, 0f, Space.World);
        }

        private void MoveLeft() {
            transform.Translate(-moveSpeed * Time.deltaTime, 0f, 0f, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D col) {
            if (!isDead && col.CompareTag("Player") && col.transform.position.y > transform.position.y) {
                isDead = true;
                animator.SetBool("isDead", true);
                StartCoroutine(KillOnAnimationEnd());
            }
        }

        private IEnumerator KillOnAnimationEnd() {
            yield return new WaitForSeconds(0.75f);
            gameObject.SetActive(false);
        }
    }
}
