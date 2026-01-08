using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    public Game game;
    public GameObject fill, move_indicator;
    public Color fill_color, accent_color;
    public Vector2Int coordinate;
    public Vector2 position;
    public Checker occupant;
    public Move move;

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
    public void Occupy(Checker occupant)
    {
        this.occupant = occupant;
    }
    public void Unoccupy()
    {
        occupant = null;
    }
    public void SetSize(float size)
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        fill.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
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
}
