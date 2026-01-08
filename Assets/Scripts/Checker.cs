using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Checker : MonoBehaviour
{
    public Game game;
    public Player player;
    public GameObject fill, outline, crown;
    public Color fill_color, accent_color;
    public Vector2Int coordinate;
    public Vector2 position;
    public bool is_king, cosmetic = false;

    public void SetFillColor(Color fill_color)
    {
        this.fill_color = fill_color;
        fill.GetComponent<Image>().color = fill_color;
    }
    public void SetAccentColor(Color accent_color)
    {
        this.accent_color = accent_color;
        outline.GetComponent<Image>().color = accent_color;
        crown.GetComponent<Image>().color = accent_color;
    }
    public void SetKing(bool king = true)
    {
        is_king = king;
        crown.SetActive(king);
    }
    public void SetSize(float size)
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        fill.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        outline.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        crown.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
    }
    public void SetPosition(Vector2 position)
    {
        this.position = position;
        GetComponent<RectTransform>().anchoredPosition = position;
    }
    public void SetPlayer(Player player)
    {
        this.player = player;
        SetFillColor(player.player_color);
    }
    public void Glow(bool glow = true)
    {
        if (glow)
        {
            fill.GetComponent<Image>().color = new Color(fill_color.r + 0.5f, fill_color.g + 0.5f, fill_color.b + 0.5f, 1);
        }
        else
        {
            fill.GetComponent<Image>().color = fill_color;
        }
    }
    public void OnPointerEnter(BaseEventData data)
    {
        if (cosmetic) return;
        game.OnCheckerPointerEnter(this);
    }
    public void OnPointerExit(BaseEventData data)
    {
        if (cosmetic) return;
        game.OnCheckerPointerExit(this);
    }
    public void OnPointerClick(BaseEventData data)
    {
        if (cosmetic) return;
        game.OnCheckerPointerClick(this);
    }
}
