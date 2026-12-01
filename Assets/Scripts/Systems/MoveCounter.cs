
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class MoveCounter : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private int maxMoves = 20;

    [Header("UI Settings")]
    [SerializeField] private TMP_Text movesText;
    [SerializeField] private Image movesBarFill;

    [Header("UI Colors")]
    [SerializeField]
    private Color normalTextColor =
        new Color32(244, 240, 255, 255);

    [SerializeField]
    private Color defeatColor =
        new Color32(255, 42, 133, 255);

    [Header("Defeat Settings")]
    [SerializeField] private float restartDelay = 3.5f;

    private int remainingMoves;
    private bool gameOver;
    private bool isWinning;

    private DefeatEffect defeatEffect;
    private PlayerMovement player;

    public int RemainingMoves => remainingMoves;

    private void Awake()
    {
        remainingMoves = maxMoves;

        defeatEffect = FindAnyObjectByType<DefeatEffect>();
        player = FindAnyObjectByType<PlayerMovement>();

        UpdateMovesUI();

        Debug.Log("Movimientos disponibles: " + remainingMoves);
    }

    public bool UseMove()
    {
        if (gameOver || remainingMoves <= 0)
            return false;

        remainingMoves--;

        UpdateMovesUI();

        Debug.Log("Movimientos restantes: " + remainingMoves);

        if (remainingMoves <= 0 && !isWinning)
        {
            gameOver = true;

            ShowDefeatUI();

            Debug.Log("¡DERROTA! Se agotaron los movimientos.");

            if (player != null)
                player.PlayDeathAnimation();
            else
                Debug.LogWarning("No se encontró PlayerMovement.");

            if (SFXManager.Instance != null)
                SFXManager.Instance.PlayPlayerDefeat();
            else
                Debug.LogWarning("No se encontró SFXManager.");

            if (defeatEffect != null)
                defeatEffect.PlayDefeat();

            StartCoroutine(RestartRoom());
        }

        return true;
    }

    private void UpdateMovesUI()
    {
        if (movesText != null)
        {
            movesText.text =
                "<b>" + remainingMoves +
                "</b> / " + maxMoves;

            movesText.color = normalTextColor;
        }

        if (movesBarFill != null)
        {
            movesBarFill.fillAmount =
                maxMoves > 0
                ? (float)remainingMoves / maxMoves
                : 0f;
        }
    }

    private void ShowDefeatUI()
    {
        if (movesText != null)
        {
            movesText.text =
                "<b>0</b> / " + maxMoves;

            movesText.color = defeatColor;
        }

        if (movesBarFill != null)
        {
            movesBarFill.fillAmount = 0f;
            movesBarFill.color = defeatColor;
        }
    }

    private IEnumerator RestartRoom()
    {
        yield return new WaitForSeconds(restartDelay);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ResetMoves()
    {
        remainingMoves = maxMoves;
        gameOver = false;
        isWinning = false;

        if (movesBarFill != null)
            movesBarFill.color = Color.cyan;

        UpdateMovesUI();
    }

    public void SetWinning()
    {
        isWinning = true;
    }
}
