
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DoorLock : MonoBehaviour
{
    private BoxCollider2D doorCollider;
    private Animator doorAnimator;

    private bool isOpening;

    public System.Action OnDoorOpened;

    private void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();

        Transform visual = transform.Find("Visual");

        if (visual != null)
            doorAnimator = visual.GetComponent<Animator>();

        doorCollider.isTrigger = false;
    }

    public bool TryOpen(PlayerInventory inventory)
    {
        if (isOpening || inventory == null)
            return false;

        if (!inventory.UseKey())
        {
            Debug.Log("Necesitas una llave para abrir esta puerta.");
            return false;
        }

        isOpening = true;

        // SONIDO: ABRIR PUERTA
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlaySound(SFXManager.Instance.doorOpen);
        }

        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("UnlockDoor");
        }
        else
        {
            Debug.LogWarning("No se encontró el Animator en el hijo Visual.");
            doorCollider.enabled = false;
        }

        Debug.Log("¡Puerta desbloqueada!");

        return true;
    }

    public void FinishOpening()
    {
        doorCollider.enabled = false;

        Debug.Log("Animación de apertura terminada.");

        OnDoorOpened?.Invoke();
    }
}
