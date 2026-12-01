
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private GameObject helpButton;

    private void Start()
    {
        // Bloquear el movimiento mientras se muestra el tutorial.
        playerMovement.enabled = false;

        // Ocultar el botón de ayuda durante el tutorial.
        helpButton.SetActive(false);
    }

    public void StartLevel()
    {
        // Cerrar el tutorial.
        tutorialPanel.SetActive(false);

        // Permitir el movimiento del jugador.
        playerMovement.enabled = true;

        // Mostrar el botón de ayuda durante la partida.
        helpButton.SetActive(true);
    }
}
