
using UnityEngine;
using TMPro;

public class YAHIHelpController : MonoBehaviour
{
    [Header("Panel de ayuda")]
    [SerializeField] private GameObject helpPanel;

    [Header("Diálogo de YAHI")]
    [SerializeField] private TMP_Text dialogueText;

    private void Start()
    {
        helpPanel.SetActive(false);
    }

    public void OpenHelp()
    {
        helpPanel.SetActive(true);

        dialogueText.text =
            "Vaya, vaya... ¿Necesitas asistencia?\n\n" +
            "Puedo recordarte los controles, explicarte las mecánicas " +
            "y recordarte tu objetivo. La solución del rompecabezas, " +
            "sin embargo, tendrás que descubrirla tú.";
    }

    public void ShowControls()
    {
        dialogueText.text =
            "CONTROLES\n\n" +
            "Utiliza W, A, S y D o las flechas del teclado para desplazarte " +
            "por la habitación. Cada movimiento consume un turno.";
    }

    public void ShowMechanics()
    {
        dialogueText.text =
            "MECÁNICAS\n\n" +
            "Puedes interactuar con los elementos del escenario, " +
            "empujar ciertos objetos y tener cuidado con los enemigos " +
            "y las trampas. Observa cómo cada acción afecta tus movimientos.";
    }

    public void ShowObjective()
    {
        dialogueText.text =
            "OBJETIVO\n\n" +
            "Explora la habitación, supera sus obstáculos y encuentra " +
            "la forma de llegar a la puerta. Administra tus movimientos " +
            "con cuidado.";
    }

    public void CloseHelp()
    {
        helpPanel.SetActive(false);
    }
}
