
using UnityEngine;
using TMPro;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("Victory UI")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryText;
    [SerializeField] private GameObject yahiAvatar;
    [SerializeField] private GameObject yahiDialogue;
    [SerializeField] private Animator yahiAnimator;

    private bool levelCompleted;

    public void CompleteLevel()
    {
        if (levelCompleted)
            return;

        levelCompleted = true;

        // SONIDO: RESULTADO DE VICTORIA
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayUIResult();
        }

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player != null)
            player.enabled = false;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (victoryText != null)
            victoryText.gameObject.SetActive(true);

        if (yahiAvatar != null)
            yahiAvatar.SetActive(true);

        if (yahiDialogue != null)
            yahiDialogue.SetActive(true);

        if (yahiAnimator != null)
            yahiAnimator.SetTrigger("Victory");

        Debug.Log("🏆 ¡NIVEL COMPLETADO!");

        StartCoroutine(VictorySequence());
    }

    private IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(2f);

        Debug.Log("Preparando siguiente nivel...");
    }
}
