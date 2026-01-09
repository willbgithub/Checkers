using UnityEngine;
public class Move
{
    private Vector2Int start_coordinate;
    private Vector2Int end_coordinate;
    private Vector2 start_position;
    private Vector2 end_position;
    private Checker checker, target;

    public void SetStartCoordinate(Vector2Int start_coordinate)
    {
        this.start_coordinate = start_coordinate;
    }
    public Vector2Int GetStartCoordinate()
    {
        return start_coordinate;
    }
    public void SetEndCoordinate(Vector2Int end_coordinate)
    {
        this.end_coordinate = end_coordinate;
    }
    public Vector2Int GetEndCoordinate()
    {
        return end_coordinate;
    }
    public void SetStartPosition(Vector2 start_position)
    {
        this.start_position = start_position;
    }
    public Vector2 GetStartPosition()
    {
        return start_position;
    }
    public void SetEndPosition(Vector2 end_position)
    {
        this.end_position = end_position;
    }
    public Vector2 GetEndPosition()
    {
        return end_position;
    }
    public void SetChecker(Checker checker)
    {
        this.checker = checker;
    }
    public Checker GetChecker()
    {
        return checker;
    }
    public void SetTarget(Checker target)
    {
        this.target = target;
    }
    public Checker GetTarget()
    {
        return target;
    }
}