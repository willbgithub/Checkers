using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Checker : MonoBehaviour
{
    [SerializeField] private GameObject fill, outline, crown;

    private Game game;
    private Player player;
    private Color fill_color, accent_color;
    private Vector2Int coordinate;
    private Vector2 position;
    private bool is_king, cosmetic = false;

    // Pointer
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

    public void SetGame(Game game)
    {
        this.game = game;
    }
    public void SetPlayer(Player player)
    {
        this.player = player;
        SetFillColor(player.player_color);
    }
    public Player GetPlayer()
    {
        return player;
    }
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
        GetComponent<RectTransform>().anchoredPosition = position;
    }
    public Vector2 GetPosition()
    {
        return position;
    }
    public void SetKing(bool king = true)
    {
        is_king = king;
        crown.SetActive(king);
    }
    public bool IsKing()
    {
        return is_king;
    }
    public void SetCosmetic(bool cosmetic = true)
    {
        this.cosmetic = cosmetic;
    }
    public void SetScale(float scale)
    {
        GetComponent<RectTransform>().localScale = new Vector3(scale, scale, scale);
    }
    public void Glow(int level)
    {
        switch(level)
        {
            case 0:
                fill.GetComponent<Image>().color = fill_color;
                break;
            case 1:
                fill.GetComponent<Image>().color = new Color(fill_color.r + 0.5f, fill_color.g + 0.5f, fill_color.b + 0.5f, 1);
                break;
            case 2:
                fill.GetComponent<Image>().color = Color.white;
                break;
        }
    }
}
