
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SpikeTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    [SerializeField] private bool isActive = true;

    [Header("Trap Sound")]
    [SerializeField] private AudioClip activateClip;
    [SerializeField] private AudioSource audioSource;

    private BoxCollider2D trapCollider;

    private void Awake()
    {
        trapCollider = GetComponent<BoxCollider2D>();
        trapCollider.isTrigger = true;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        Grid grid = FindAnyObjectByType<Grid>();

        if (grid != null)
        {
            Vector3Int cell = grid.WorldToCell(transform.position);
            transform.position = grid.GetCellCenterWorld(cell);
        }
    }

    public bool CanActivate()
    {
        return isActive && trapCollider.enabled;
    }

    public void SetActive(bool active)
    {
        isActive = active;
    }

    public void ActivateSound()
    {
        if (audioSource != null && activateClip != null)
        {
            audioSource.PlayOneShot(activateClip);
        }
    }
}
