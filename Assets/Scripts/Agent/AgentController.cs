using UnityEngine;

public class AgentController : MonoBehaviour
{

    private IEnvironment environment;
    private State currentState;

    private void Start()
    {
        environment = GetComponent<EnvironmentController>();

        if (environment == null)
        {
            Debug.LogError("EnvironmentController não encontrado no jogador");
            enabled = false;
            return;
        }

        currentState = environment.ObserveState();
    }

    private void ExecuteAction(ActionType action)
    {
        environment.ExecuteAction(action);
    }

}