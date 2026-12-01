
using UnityEngine;

public class DoorAnimationEvents : MonoBehaviour
{
    private DoorLock doorLock;

    [SerializeField] private GameObject exitThreshold;

    private void Awake()
    {
        doorLock = GetComponentInParent<DoorLock>();
    }

    public void FinishOpening()
    {
        if (exitThreshold != null)
            exitThreshold.SetActive(true);

        if (doorLock != null)
            doorLock.FinishOpening();
        else
            Debug.LogWarning("No se encontró DoorLock en el objeto padre.");
    }
}
