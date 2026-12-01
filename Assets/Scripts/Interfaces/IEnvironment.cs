using UnityEngine;

public interface IEnvironment
{
    State ObserveState();

    ActionType[] GetAvailableActions();

    void ExecuteAction(ActionType action);
}