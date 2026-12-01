
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private int keyCount = 0;

    public int KeyCount => keyCount;

    public bool HasKey => keyCount > 0;

    // Agregar una llave al inventario.
    public void AddKey()
    {
        keyCount++;

        // SONIDO: RECOGER LLAVE
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayKeyPickup();
        }

        Debug.Log("Llaves disponibles: " + keyCount);
    }

    // Utilizar una llave.
    public bool UseKey()
    {
        if (keyCount <= 0)
            return false;

        keyCount--;

        Debug.Log("Llaves restantes: " + keyCount);

        return true;
    }
}
