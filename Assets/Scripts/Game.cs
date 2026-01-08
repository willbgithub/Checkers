using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.Table;

public class Game : MonoBehaviour
{
    public Settings settings;
    public GameObject cell_board, checker_board;
    public Cell cell_prefab;
    public Checker checker_prefab;
    public Player player_1, player_2;
    public PlayerPanel player_panel_1, player_panel_2;
    public Color tile_1, tile_2, accent_color;

    private Player active_player;
    private const int SIZE = 8;
    private const float CELL_SIZE = 120f;

    public void SwapTurn()
    {
        if (active_player == player_1)
        {
            active_player = player_2;
            player_panel_2.SetActive();
            player_panel_1.SetActive(false);
        }
        else
        {
            active_player = player_1;
            player_panel_1.SetActive();
            player_panel_2.SetActive(false);
        }
    }
    public void OnCellPointerEnter(Cell cell)
    {

    }
    public void OnCellPointerExit(Cell cell)
    {

    }
    public void OnCellPointerClick(Cell cell)
    {

    }
    public void OnCheckerPointerEnter(Checker checker)
    {
        if (checker.player == active_player)
        {
            checker.Glow();
        }
    }
    public void OnCheckerPointerExit(Checker checker)
    {
        checker.Glow(false);
    }
    public void OnCheckerPointerClick(Checker checker)
    {

    }
    // Setup
    void Start()
    {
        PlayerSetup();
        GenerateBoard();
    }
    void PlayerSetup()
    {
        player_panel_1.checker.cosmetic = true;
        player_panel_2.checker.cosmetic = true;
        player_panel_1.checker.SetAccentColor(accent_color);
        player_panel_2.checker.SetAccentColor(accent_color);
        player_panel_1.SetPlayer(player_1);
        player_panel_2.SetPlayer(player_2);
        if (settings.starting_player == player_1)
        {
            active_player = player_1;
            player_panel_1.SetActive();
            player_panel_2.SetActive(false);
        }
        else
        {
            active_player = player_2;
            player_panel_1.SetActive(false);
            player_panel_2.SetActive();
        }
    }
    void GenerateBoard()
    {
        cell_board.GetComponent<GridLayoutGroup>().cellSize = new Vector2(CELL_SIZE, CELL_SIZE);
        cell_board.GetComponent<GridLayoutGroup>().constraintCount = SIZE;
        bool lava = true;
        float startingX = -(CELL_SIZE * SIZE / 2) + (CELL_SIZE / 2);
        Vector2 position = new Vector2(startingX, (CELL_SIZE * SIZE / 2) - (CELL_SIZE / 2));
        for (int row = 0; row < SIZE; row++)
        {
            for (int column = 0; column < SIZE; column++)
            {
                // spawn cell
                Cell cell = Instantiate(cell_prefab, cell_board.transform);
                cell.game = this;
                cell.SetSize(CELL_SIZE);
                if (lava)
                    cell.SetFillColor(tile_1);
                else
                    cell.SetFillColor(tile_2);
                cell.coordinate = new Vector2Int(column, row);
                cell.position = position;
                cell.SetMove(null);
                // spawn checker
                if (!lava && row <= 2 || !lava && row >= 5)
                {
                    Checker checker = Instantiate(checker_prefab, checker_board.transform);
                    checker.game = this;
                    if (row <= 2)
                    {
                        checker.SetPlayer(player_1);
                    }
                    else
                    {
                        checker.SetPlayer(player_2);
                    }
                    checker.SetSize(CELL_SIZE);
                    checker.SetKing(false);
                    checker.SetAccentColor(accent_color);
                    checker.coordinate = new Vector2Int(column, row);
                    checker.SetPosition(position);
                }
                position.x += CELL_SIZE;
                lava = !lava;
            }
            position.x = startingX;
            position.y -= CELL_SIZE;
            lava = !lava;
        }
    }
}
