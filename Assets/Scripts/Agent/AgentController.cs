using UnityEngine;

public class AgentController : MonoBehaviour
{
    private ILearningMethod learningMethod;
    private IEnvironment environment;
    private State currentState;

    private void Start()
    {
        environment = GetComponent<EnvironmentController>();
            
        learningMethod = GetComponent<QLearning>();

        if (environment == null || learningMethod == null)
        {
            Debug.LogError("Componentes necessários não encontrados no jogador");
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