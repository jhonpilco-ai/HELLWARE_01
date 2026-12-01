
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class KeyItem : MonoBehaviour
{
    private Collider2D keyCollider;
    private SpriteRenderer keyRenderer;
    private Animator keyAnimator;

    private bool isCollected;

    [SerializeField] private float collectAnimationDuration = 0.8f;

    private void Awake()
    {
        keyCollider = GetComponent<Collider2D>();
        keyRenderer = GetComponentInChildren<SpriteRenderer>();
        keyAnimator = GetComponentInChildren<Animator>();

        keyCollider.isTrigger = true;

        Grid grid = FindAnyObjectByType<Grid>();

        if (grid != null)
        {
            Vector3Int cell = grid.WorldToCell(transform.position);
            transform.position = grid.GetCellCenterWorld(cell);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected)
            return;

        PlayerInventory inventory =
            other.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        isCollected = true;
        inventory.AddKey();

        keyCollider.enabled = false;

        if (keyAnimator != null)
            keyAnimator.SetTrigger("Collect");

        StartCoroutine(CollectKey());
    }

    private IEnumerator CollectKey()
    {
        yield return new WaitForSeconds(collectAnimationDuration);

        Destroy(gameObject);
    }

    public void SetHidden(bool hidden)
    {
        if (keyRenderer != null)
            keyRenderer.enabled = !hidden;

        if (keyCollider != null)
            keyCollider.enabled = !hidden;
    }
}
