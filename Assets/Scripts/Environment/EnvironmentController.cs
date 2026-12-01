using UnityEngine;

public class EnvironmentController : MonoBehaviour, IEnvironment
{
    private PlayerMovement playerMovement;
    private EnvironmentObserver environmentObserver;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        environmentObserver = GetComponent<EnvironmentObserver>();

        if (playerMovement == null || environmentObserver == null)
        {
            Debug.LogError("Componentes necessários não encontrados no jogador");
            enabled = false;
        }
    }

    public State ObserveState()
    {
        return environmentObserver.ObserveState();
    }

    public ActionType[] GetAvailableActions()
    {
        return playerMovement.GetAvailableActions();
    }

    public void ExecuteAction(ActionType action)
    {
        playerMovement.ExecuteAction(action);
    }
}