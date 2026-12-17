using UnityEngine;

public class EnvironmentObserver : MonoBehaviour
{
    [Header("Columns")]
    [SerializeField]
    private Transform[] columnPositions;

    [Header("Distance")]
    [SerializeField]
    private float nearDistance = 2f;

    [SerializeField]
    private float mediumDistance = 5f;

    public State ObserveState()
    {
        // Cria uma entrada para cada coluna configurada.
        int columnCount = columnPositions == null ? 0 : columnPositions.Length;
        ObstacleInfo[] columnInfo = new ObstacleInfo[columnCount];
        float[] closestDistances = new float[columnCount];

        for (int i = 0; i < closestDistances.Length; i++)
            closestDistances[i] = Mathf.Infinity;

        // Busca os obstáculos uma única vez e mantém o mais próximo por coluna.
        Obstacle[] obstacles = FindObjectsByType<Obstacle>(FindObjectsSortMode.None);

        foreach (Obstacle obstacle in obstacles)
        {
            int column = GetClosestColumn(obstacle.transform.position.x);
            if (column < 0)
                continue;

            float distance = Mathf.Abs(obstacle.transform.position.y - transform.position.y);
            if (distance >= closestDistances[column])
                continue;

            closestDistances[column] = distance;
            columnInfo[column] = new ObstacleInfo
            {
                reward = obstacle.reward,
                distance = DiscretizeDistance(distance)
            };
        }

        return new State
        {
            agentColumn = GetClosestColumn(transform.position.x),
            columns = columnInfo
        };
    }

    private int GetClosestColumn(float xPosition)
    {
        if (columnPositions == null || columnPositions.Length == 0)
            return -1;

        int closestColumn = -1;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < columnPositions.Length; i++)
        {
            if (columnPositions[i] == null)
                continue;

            float distance = Mathf.Abs(xPosition - columnPositions[i].position.x);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestColumn = i;
            }
        }

        return closestColumn;
    }

    private int DiscretizeDistance(float distance)
    {
        if (distance <= nearDistance)
            return 2;

        if (distance <= mediumDistance)
            return 1;

        return 0;
    }
}
