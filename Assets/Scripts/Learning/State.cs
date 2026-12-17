public struct ObstacleInfo
{
    public int reward;
    public int distance;
}

public struct State
{
    public int agentColumn;
    public ObstacleInfo[] columns;
}
