
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveDuration = 0.15f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private LayerMask pushableLayer;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private BoxCollider2D enemyCollider;

    private bool isMoving;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<BoxCollider2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (animator == null)
            Debug.LogError("No se encontró Animator en " + name);
    }

    public bool Kick(Vector2 direction)
    {
        if (isMoving || isDead || direction == Vector2.zero)
            return false;

        PlayHurtAnimation(direction);
        StartCoroutine(MoveOneCell(direction));

        return true;
    }

    private void PlayHurtAnimation(Vector2 direction)
    {
        if (animator == null)
            return;

        string trigger = "";

        if (direction == Vector2.up)
            trigger = "HurtDown";
        else if (direction == Vector2.down)
            trigger = "HurtUp";
        else if (direction == Vector2.left)
            trigger = "HurtRight";
        else if (direction == Vector2.right)
            trigger = "HurtLeft";

        if (!string.IsNullOrEmpty(trigger))
        {
            animator.ResetTrigger("HurtDown");
            animator.ResetTrigger("HurtLeft");
            animator.ResetTrigger("HurtRight");
            animator.ResetTrigger("HurtUp");

            animator.SetTrigger(trigger);
        }
    }

    private IEnumerator MoveOneCell(Vector2 direction)
    {
        isMoving = true;

        Vector2 start = rb.position;
        Vector2 target = start + direction;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            enemyCollider.bounds.center,
            enemyCollider.bounds.size * 0.98f,
            0f,
            direction,
            1f,
            obstacleLayer | pushableLayer | enemyLayer
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null ||
                hit.collider == enemyCollider)
                continue;

            if (hit.distance >= 0.99f)
                continue;

            int hitLayer = 1 << hit.collider.gameObject.layer;

            // Pared: el robot se destruye.
            if ((obstacleLayer.value & hitLayer) != 0)
            {
                yield return StartCoroutine(Die());
                yield break;
            }

            // Cubo: el robot también se destruye.
            if ((pushableLayer.value & hitLayer) != 0)
            {
                yield return StartCoroutine(Die());
                yield break;
            }

            // Otro enemigo: se detiene.
            if ((enemyLayer.value & hitLayer) != 0)
            {
                isMoving = false;
                yield break;
            }
        }

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(elapsed / moveDuration);

            rb.MovePosition(
                Vector2.Lerp(start, target, progress)
            );

            yield return new WaitForFixedUpdate();
        }

        rb.position = target;
        isMoving = false;
    }

    private IEnumerator Die()
    {
        if (isDead)
            yield break;

        isDead = true;
        isMoving = true;

        // Evita nuevas colisiones durante la destrucción.
        enemyCollider.enabled = false;

        // SONIDO: MUERTE DEL ESQUELETO
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayEnemyDeath();
        }

        if (animator != null)
        {
            animator.ResetTrigger("Death");
            animator.SetTrigger("Death");

            // Espera hasta que comience el estado Death.
            yield return null;

            float timeout = 1f;
            float elapsed = 0f;

            while (!animator.GetCurrentAnimatorStateInfo(0)
                .IsName("Death") && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Espera a que termine la animación.
            while (animator.GetCurrentAnimatorStateInfo(0)
                .IsName("Death") &&
                animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            {
                yield return null;
            }
        }

        Destroy(gameObject);
    }
}
