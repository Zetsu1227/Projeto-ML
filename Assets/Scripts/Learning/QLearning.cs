using System.Collections.Generic;
using UnityEngine;

public class QLearning : MonoBehaviour, ILearningMethod
{
    // Hiperparâmetros do algoritmo de aprendizado.
    [Header("Learning parameters")]
    [SerializeField] private float learningRate = 0.1f;
    [SerializeField] private float discountFactor = 0.95f;
    [SerializeField] private float explorationRate = 1.0f;
    [SerializeField] private float minExplorationRate = 0.05f;
    [SerializeField] private float explorationDecay = 0.995f;

    private readonly ActionType[] actions =
    {
        ActionType.Left,
        ActionType.Right,
        ActionType.Stay
    };

    // Cada estado possui um valor Q para cada ação.
    private readonly Dictionary<string, float[]> qTable = new Dictionary<string, float[]>();

    // Escolhe uma ação usando exploração ou aproveitamento.
    public ActionType ChooseAction(State state)
    {
        string stateKey = GetStateKey(state);
        EnsureStateExists(stateKey);

        if (Random.value < explorationRate)
            return actions[Random.Range(0, actions.Length)];

        float[] values = qTable[stateKey];
        float maxValue = values[0];
        List<int> bestActions = new List<int> { 0 };

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
                bestActions.Clear();
                bestActions.Add(i);
            }
            else if (values[i] == maxValue)
            {
                bestActions.Add(i);
            }
        }

        int chosenIndex = bestActions[Random.Range(0, bestActions.Count)];
        return actions[chosenIndex];
    }

    // Atualiza o valor Q com base na recompensa e no melhor valor futuro estimado.
    public void Learn(State state, ActionType action, float reward, State nextState, bool episodeEnded)
    {
        string stateKey = GetStateKey(state);
        string nextStateKey = GetStateKey(nextState);

        EnsureStateExists(stateKey);
        EnsureStateExists(nextStateKey);

        int actionIndex = System.Array.IndexOf(actions, action);
        float oldQ = qTable[stateKey][actionIndex];
        float maxNextQ = 0f;

        if (!episodeEnded)
        {
            float[] nextValues = qTable[nextStateKey];
            maxNextQ = nextValues[0];

            for (int i = 1; i < nextValues.Length; i++)
            {
                if (nextValues[i] > maxNextQ)
                    maxNextQ = nextValues[i];
            }
        }

        float newQ = oldQ + learningRate * (reward + discountFactor * maxNextQ - oldQ);
        qTable[stateKey][actionIndex] = newQ;
    }

    // Reduz a exploração gradualmente até o limite mínimo configurado.
    public void DecayExploration()
    {
        explorationRate = Mathf.Max(minExplorationRate, explorationRate * explorationDecay);
    }

    // Cria uma entrada para o estado caso ele ainda não exista.
    private void EnsureStateExists(string stateKey)
    {
        if (!qTable.ContainsKey(stateKey))
            qTable[stateKey] = new float[actions.Length];
    }

    // Monta uma chave com a posição do agente e os dados de todas as colunas.
    private string GetStateKey(State state)
    {
        System.Text.StringBuilder key = new System.Text.StringBuilder();
        key.Append(state.agentColumn);

        if (state.columns == null)
            return key.ToString();

        foreach (ObstacleInfo column in state.columns)
            key.Append($"|{column.reward},{column.distance}");

        return key.ToString();
    }
}
