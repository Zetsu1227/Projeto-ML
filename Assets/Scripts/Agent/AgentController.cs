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
            Debug.LogError("Required components were not found on the player.");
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
