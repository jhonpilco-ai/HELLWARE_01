
using UnityEngine;
using System.Collections;

public class DefeatEffect : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image flashImage;
    [SerializeField] private float flashDuration = 1.2f;

    public void PlayDefeat()
    {
        StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        flashImage.enabled = true;

        Color color = flashImage.color;
        color.a = 0f;
        flashImage.color = color;

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(0f, 0.75f, elapsed / flashDuration);
            flashImage.color = color;

            yield return null;
        }

        color.a = 0.75f;
        flashImage.color = color;
    }
}
