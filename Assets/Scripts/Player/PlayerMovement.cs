
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Columns")]
    [SerializeField]
    private Transform[] columnPositions;

    private int currentColumn;

    private void Start()
    {
        currentColumn = GetAgentColumn();
    }

    public void ExecuteAction(ActionType action)
    {
        switch (action)
        {
            case ActionType.Left:
                MoveLeft();
                break;

            case ActionType.Right:
                MoveRight();
                break;

            case ActionType.Stay:
                break;
        }
    }

    private void MoveLeft()
    {
        if (currentColumn > 0)
        {
            currentColumn--;
            MoveToColumn(currentColumn);
        }
    }

    private void MoveRight()
    {
        if (currentColumn < columnPositions.Length - 1)
        {
            currentColumn++;
            MoveToColumn(currentColumn);
        }
    }

    private void MoveToColumn(int column)
    {
        transform.position = new Vector3(
            columnPositions[column].position.x,
            transform.position.y,
            transform.position.z
        );
    }

    private int GetAgentColumn()
    {
        int closestColumn = 0;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < columnPositions.Length; i++)
        {
            float distance = Mathf.Abs(
                transform.position.x -
                columnPositions[i].position.x
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestColumn = i;
            }
        }

        return closestColumn;
    }

    public ActionType[] GetAvailableActions()
    {
        return ActionManager.GetAvailableActions(
            currentColumn,
            columnPositions.Length
        );
    }
}
