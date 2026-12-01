using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap floorTilemap;

    [Header("Movement Settings")]
    [SerializeField] private float moveDuration = 0.22f;
    [SerializeField] private float moveCooldown = 0.12f;
    [SerializeField] private float kickImpactDelay = 0.05f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private LayerMask pushableLayer;
    [SerializeField] private LayerMask enemyLayer;

    private Rigidbody2D rb;
    private BoxCollider2D playerCollider;
    private MoveCounter moveCounter;
    private Animator animator;
    private Transform visualTransform;
    private Vector3 visualBaseScale;

    private bool isMoving;
    private bool isDead;
    private bool levelWon;
    private float nextMoveTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            visualTransform = animator.transform;
            visualBaseScale = visualTransform.localScale;
        }
        else
        {
            Debug.LogError("No se encontró Animator dentro de Player.");
        }

        rb.gravityScale = 0;
        rb.freezeRotation = true;

        moveCounter = GetComponent<MoveCounter>();

        if (grid == null || floorTilemap == null)
        {
            Debug.LogError("Asigna Grid y Tilemap_Floor al PlayerMovement.");
            enabled = false;
            return;
        }

        Vector3Int currentCell = grid.WorldToCell(rb.position);
        Vector3 center = grid.GetCellCenterWorld(currentCell);
        rb.position = new Vector2(center.x, center.y);
    }

    private void UpdateVisualDirection(Vector2 direction)
    {
        if (visualTransform == null || isDead)
            return;

        Vector3 scale = visualBaseScale;

        if (direction == Vector2.left)
            scale.x = -Mathf.Abs(visualBaseScale.x);
        else
            scale.x = Mathf.Abs(visualBaseScale.x);

        scale.y = Mathf.Abs(visualBaseScale.y);
        visualTransform.localScale = scale;
    }

    // ==========================================
    // TECLADO Y CONTROLES TACTILES
    // ==========================================

    private void Update()
    {
        if (isDead || levelWon || isMoving || Time.time < nextMoveTime)
            return;

        Vector2 direction = Vector2.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            direction = Vector2.up;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            direction = Vector2.down;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            direction = Vector2.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            direction = Vector2.right;

        if (direction != Vector2.zero)
            RequestMove(direction);
    }

    // Metodos publicos para botones UI

    public void MoveUp()
    {
        RequestMove(Vector2.up);
    }

    public void MoveDown()
    {
        RequestMove(Vector2.down);
    }

    public void MoveLeft()
    {
        RequestMove(Vector2.left);
    }

    public void MoveRight()
    {
        RequestMove(Vector2.right);
    }

    // Solicitud centralizada de movimiento

    private void RequestMove(Vector2 direction)
    {
        // isActiveAndEnabled bloquea tambien los botones UI
        // cuando otro script desactiva el movimiento.
        if (!isActiveAndEnabled || isDead || levelWon ||
            isMoving || Time.time < nextMoveTime)
            return;

        UpdateVisualDirection(direction);
        StartCoroutine(Move(direction));
    }

    private Collider2D GetObstacleAtPosition(Vector2 position)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            position,
            playerCollider.bounds.size * 1.5f,
            0f,
            obstacleLayer
        );

        foreach (Collider2D hit in hits)
        {
            if (hit == null || hit == playerCollider)
                continue;

            return hit;
        }

        return null;
    }

    private RaycastHit2D FindFirstHit(
        Vector2 origin,
        Vector2 size,
        Vector2 direction,
        LayerMask layers,
        Collider2D ignoredCollider)
    {
        size *= 0.98f;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            origin,
            size,
            0f,
            direction,
            1f,
            layers
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            if (hit.collider == ignoredCollider ||
                hit.collider == playerCollider)
                continue;

            return hit;
        }

        return default;
    }

    // ANIMACION DE PATADA

    private void PlayKickAnimation()
    {
        if (animator == null || isDead)
            return;

        animator.SetBool("IsMoving", false);
        animator.ResetTrigger("Kick");
        animator.SetTrigger("Kick");
    }

    // ANIMACION DE DAÑO

    private void PlayHurtAnimation()
    {
        if (animator == null || isDead)
            return;

        animator.SetBool("IsMoving", false);
        animator.ResetTrigger("Hurt");
        animator.SetTrigger("Hurt");
    }

    // ANIMACION DE DERROTA

    public void PlayDeathAnimation()
    {
        if (animator == null || isDead)
            return;

        isDead = true;

        StopAllCoroutines();

        isMoving = false;

        animator.SetBool("IsMoving", false);

        animator.ResetTrigger("Hurt");
        animator.ResetTrigger("Kick");
        animator.ResetTrigger("Victory");

        animator.SetTrigger("Death");

        Debug.Log("Animación Death activada. Prioridad de derrota establecida.");
    }

    // ANIMACION DE VICTORIA

    public void PlayVictoryAnimation()
    {
        if (animator == null || isDead)
            return;

        animator.SetBool("IsMoving", false);
        animator.ResetTrigger("Victory");
        animator.SetTrigger("Victory");
    }

    private IEnumerator Move(Vector2 direction)
    {
        if (isDead)
            yield break;

        isMoving = true;

        if (moveCounter != null && moveCounter.RemainingMoves <= 0)
        {
            FinishMove();
            yield break;
        }

        Vector3Int currentCell = grid.WorldToCell(rb.position);

        Vector3Int nextCell = currentCell + new Vector3Int(
            Mathf.RoundToInt(direction.x),
            Mathf.RoundToInt(direction.y),
            0
        );

        if (!floorTilemap.HasTile(nextCell))
        {
            FinishMove();
            yield break;
        }

        Vector3 targetWorld = grid.GetCellCenterWorld(nextCell);
        Vector2 targetPosition = new Vector2(targetWorld.x, targetWorld.y);

        Collider2D obstacle = GetObstacleAtPosition(targetPosition);

        if (obstacle != null)
        {
            Debug.Log("Pared detectada: " + obstacle.name);

            if (moveCounter != null)
                moveCounter.UseMove();

            FinishMove();
            yield break;
        }

        RaycastHit2D playerHit = FindFirstHit(
            playerCollider.bounds.center,
            playerCollider.bounds.size,
            direction,
            pushableLayer | enemyLayer,
            playerCollider
        );

        // MOVIMIENTO NORMAL

        if (playerHit.collider == null)
        {
            yield return StartCoroutine(MovePlayer(targetPosition));

            FinishMove();
            yield break;
        }

        int hitLayer = 1 << playerHit.collider.gameObject.layer;

        // INTERACCION CON CAJAS

        if ((pushableLayer.value & hitLayer) != 0)
        {
            Collider2D boxCollider = playerHit.collider;
            Rigidbody2D boxRb = boxCollider.attachedRigidbody;

            if (boxRb == null)
            {
                FinishMove();
                yield break;
            }

            GridObject gridObject = boxRb.GetComponent<GridObject>();

            if (gridObject == null || !gridObject.IsStone)
            {
                FinishMove();
                yield break;
            }

            Vector3Int boxCell = grid.WorldToCell(boxRb.position);

            Vector3Int nextBoxCell = boxCell + new Vector3Int(
                Mathf.RoundToInt(direction.x),
                Mathf.RoundToInt(direction.y),
                0
            );

            if (!floorTilemap.HasTile(nextBoxCell))
            {
                PlayServerHitEffect(boxRb);

                if (moveCounter != null)
                    moveCounter.UseMove();

                FinishMove();
                yield break;
            }

            Vector3 boxTargetWorld = grid.GetCellCenterWorld(nextBoxCell);

            Vector2 boxTargetPosition = new Vector2(
                boxTargetWorld.x,
                boxTargetWorld.y
            );

            Collider2D boxObstacle = GetObstacleAtPosition(boxTargetPosition);

            RaycastHit2D boxHit = FindFirstHit(
                boxCollider.bounds.center,
                boxCollider.bounds.size,
                direction,
                obstacleLayer | pushableLayer | enemyLayer,
                boxCollider
            );

            if (boxObstacle != null || boxHit.collider != null)
            {
                PlayServerHitEffect(boxRb);

                if (moveCounter != null)
                    moveCounter.UseMove();

                FinishMove();
                yield break;
            }

            Physics2D.IgnoreCollision(playerCollider, boxCollider, true);

            PlayKickAnimation();

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlayPushStone();

            yield return new WaitForSeconds(kickImpactDelay);

            if (isDead)
                yield break;

            yield return StartCoroutine(MoveBox(boxRb, boxTargetPosition));

            Physics2D.IgnoreCollision(playerCollider, boxCollider, false);

            PlayServerHitEffect(boxRb);

            if (moveCounter != null)
                moveCounter.UseMove();

            FinishMove();
            yield break;
        }

        // INTERACCION CON ENEMIGOS

        if ((enemyLayer.value & hitLayer) != 0)
        {
            Debug.Log("Enemigo detectado: " + playerHit.collider.name);

            EnemyMovement enemy =
                playerHit.collider.GetComponentInParent<EnemyMovement>();

            if (enemy != null && enemy.Kick(direction))
            {
                PlayKickAnimation();

                if (SFXManager.Instance != null)
                    SFXManager.Instance.PlayEnemyHit();

                if (moveCounter != null)
                    moveCounter.UseMove();
            }
            else
            {
                Debug.LogWarning("El enemigo no pudo recibir el golpe.");
            }

            FinishMove();
            yield break;
        }

        FinishMove();
    }

    private void PlayServerHitEffect(Rigidbody2D boxRb)
    {
        if (boxRb == null)
            return;

        ServerHitEffect serverEffect =
            boxRb.GetComponent<ServerHitEffect>();

        if (serverEffect != null)
            serverEffect.PlayHit();
    }

    private IEnumerator CompleteLevelAfterDelay()
    {
        PlayVictoryAnimation();

        yield return new WaitForSeconds(1f);

        LevelManager levelManager =
            FindFirstObjectByType<LevelManager>();

        if (levelManager != null)
            levelManager.CompleteLevel();
    }

    private void CheckDoorAtFront()
    {
        if (isDead || levelWon)
            return;

        PlayerInventory inventory = GetComponent<PlayerInventory>();

        if (inventory == null || !inventory.HasKey)
            return;

        DoorLock[] doors =
            FindObjectsByType<DoorLock>(FindObjectsSortMode.None);

        Vector3Int playerCell = grid.WorldToCell(rb.position);

        foreach (DoorLock door in doors)
        {
            Vector3Int doorCell = grid.WorldToCell(door.transform.position);
            Vector3Int difference = doorCell - playerCell;

            bool adjacent =
                Mathf.Abs(difference.x) + Mathf.Abs(difference.y) == 1;

            if (!adjacent)
                continue;

            if (!door.TryOpen(inventory))
                continue;

            // La victoria queda asegurada: no mas movimientos ni derrota.
            levelWon = true;

            if (moveCounter != null)
                moveCounter.SetWinning();

            door.OnDoorOpened += () =>
            {
                StartCoroutine(CompleteLevelAfterDelay());
            };

            return;
        }
    }

    private SpikeTrap FindActiveTrap(Vector2 position)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            position,
            playerCollider.bounds.size * 0.9f,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            SpikeTrap trap = hit.GetComponent<SpikeTrap>();

            if (trap != null && trap.CanActivate())
                return trap;
        }

        return null;
    }

    private IEnumerator MovePlayer(
        Vector2 targetPosition,
        bool checkTrap = true,
        bool updateMovementAnimation = true)
    {
        if (isDead)
            yield break;

        Vector2 startPosition = rb.position;

        if (animator != null && updateMovementAnimation)
            animator.SetBool("IsMoving", true);

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            if (isDead)
                yield break;

            elapsed += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(elapsed / moveDuration);

            rb.MovePosition(
                Vector2.Lerp(startPosition, targetPosition, progress)
            );

            yield return new WaitForFixedUpdate();
        }

        if (isDead)
            yield break;

        rb.position = targetPosition;

        if (animator != null && updateMovementAnimation)
            animator.SetBool("IsMoving", false);

        SpikeTrap trap = checkTrap ? FindActiveTrap(targetPosition) : null;

        // La puerta se revisa ANTES de descontar el movimiento,
        // pero solo si la casilla no tiene pinchos.
        if (checkTrap && trap == null)
            CheckDoorAtFront();

        if (moveCounter != null)
            moveCounter.UseMove();

        if (isDead)
            yield break;

        if (updateMovementAnimation && SFXManager.Instance != null)
            SFXManager.Instance.PlayPlayerStep();

        if (trap == null)
            yield break;

        Debug.Log("¡Pinchos activados! El jugador retrocede.");

        trap.ActivateSound();

        PlayHurtAnimation();

        yield return StartCoroutine(
            MovePlayer(startPosition, false, false)
        );
    }

    private IEnumerator MoveBox(Rigidbody2D boxRb, Vector2 boxTarget)
    {
        if (isDead)
            yield break;

        Vector2 boxStart = boxRb.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            if (isDead)
                yield break;

            elapsed += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(elapsed / moveDuration);

            boxRb.MovePosition(
                Vector2.Lerp(boxStart, boxTarget, progress)
            );

            yield return new WaitForFixedUpdate();
        }

        if (isDead)
            yield break;

        boxRb.position = boxTarget;

        StoneKeyInteraction keyInteraction =
            boxRb.GetComponent<StoneKeyInteraction>();

        if (keyInteraction != null)
            keyInteraction.UpdateKeyVisibility();
    }

    private void FinishMove()
    {
        if (isDead)
            return;

        nextMoveTime = Time.time + moveCooldown;
        isMoving = false;
    }
}