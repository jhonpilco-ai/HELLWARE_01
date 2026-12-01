using UnityEngine;
using System.Collections;

public class ServerHitEffect : MonoBehaviour
{
    [Header("Impact Effect")]
    [SerializeField] private float shakeAmount = 0.04f;
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float flashDuration = 0.15f;

    private SpriteRenderer spriteRenderer;
    private Vector3 originalPosition;
    private Color originalColor;
    private Coroutine effectCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalPosition = transform.localPosition;

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void PlayHit()
    {
        Debug.Log("¡IMPACTO EN EL SERVIDOR!");

        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);

            // Evitar que quede desplazado por una sacudida anterior.
            transform.localPosition = originalPosition;
        }

        // Guardar la posición ACTUAL del servidor.
        originalPosition = transform.localPosition;

        effectCoroutine = StartCoroutine(HitEffect());
    }

    private IEnumerator HitEffect()
    {
        float elapsed = 0f;

        // Sacudida breve
        while (elapsed < shakeDuration)
        {
            Vector2 offset = Random.insideUnitCircle * shakeAmount;
            transform.localPosition = originalPosition + new Vector3(offset.x, offset.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;

        // Flash de cortocircuito
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 0.85f, 0.35f);

            yield return new WaitForSeconds(flashDuration);

            spriteRenderer.color = originalColor;
        }

        effectCoroutine = null;
    }
}
