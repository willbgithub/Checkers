using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    [SerializeField] private GameObject fill, move_indicator;

    private Game game;
    private Color fill_color, accent_color;
    private Vector2Int coordinate;
    private Vector2 position;
    [SerializeField] private Checker occupant;
    private Move move;

    // Pointer
    public void OnPointerEnter(BaseEventData data)
    {
        game.OnCellPointerEnter(this);
    }
    public void OnPointerExit(BaseEventData data)
    {
        game.OnCellPointerExit(this);
    }
    public void OnPointerClick(BaseEventData data)
    {
        game.OnCellPointerClick(this);
    }
    public void SetGame(Game game)
    {
        this.game = game;
    }
    public void SetFillColor(Color fill_color)
    {
        this.fill_color = fill_color;
        fill.GetComponent<Image>().color = fill_color;
    }
    public void SetAccentColor(Color accent_color)
    {
        this.accent_color = accent_color;
        move_indicator.GetComponent<Image>().color = accent_color;
    }
    public void SetCoordinate(Vector2Int coordinate)
    {
        this.coordinate = coordinate;
    }
    public Vector2Int GetCoordinate()
    {
        return coordinate;
    }
    public void SetPosition(Vector2 position)
    {
        this.position = position;
    }
    public Vector2 GetPosition()
    {
        return position;
    }
    public void Occupy(Checker occupant)
    {
        Debug.Log(coordinate + ".Occupy(" + occupant + ")");
        this.occupant = occupant;
    }
    public Checker GetOccupant()
    {
        return occupant;
    }
    public void SetMove(Move move)
    {
        this.move = move;
        if (move == null)
        {
            move_indicator.SetActive(false);
        }
        else
        {
            move_indicator.SetActive(true);
        }
    }
    public Move GetMove()
    {
        return move;
    }
    public void SetScale(float scale)
    {
        GetComponent<RectTransform>().localScale = new Vector3(scale, scale, scale);
    }
}
