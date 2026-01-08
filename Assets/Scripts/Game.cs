using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.Table;

public class Game : MonoBehaviour
{
    [SerializeField] private Settings settings;
    [SerializeField] private GameObject cell_board, checker_board;
    [SerializeField] private Cell cell_prefab;
    [SerializeField] private Checker checker_prefab;
    [SerializeField] private Player player_1, player_2;
    [SerializeField] private PlayerPanel player_panel_1, player_panel_2;
    [SerializeField] private Color tile_1, tile_2, accent_color;
    [SerializeField] private int size = 8;
    [SerializeField] private float cell_size = 120f;

    private Player active_player;
    private Checker selected_checker;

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
        if (checker.GetPlayer() == active_player)
        {
            checker.Glow(1);
        }
    }
    public void OnCheckerPointerExit(Checker checker)
    {
        if (checker != selected_checker)
        {
            checker.Glow(0);
        }
    }
    public void OnCheckerPointerClick(Checker checker)
    {
        if (checker.GetPlayer() == active_player)
        {
            // Select checker
            // Unselect previous checker
            if (selected_checker)
            {
                selected_checker.Glow(0);
            }
            checker.Glow(2);
            selected_checker = checker;
        }
    }
    // Setup
    void Start()
    {
        PlayerSetup();
        GenerateBoard();
    }
    void PlayerSetup()
    {
        player_panel_1.checker.SetCosmetic();
        player_panel_2.checker.SetCosmetic();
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
        cell_board.GetComponent<GridLayoutGroup>().cellSize = new Vector2(cell_size, cell_size);
        cell_board.GetComponent<GridLayoutGroup>().constraintCount = size;
        bool lava = true;
        float startingX = -(cell_size * size / 2) + (cell_size / 2), scale = cell_size / 100;
        Vector2 position = new Vector2(startingX, (cell_size * size / 2) - (cell_size / 2));
        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
            {
                // spawn cell
                Cell cell = Instantiate(cell_prefab, cell_board.transform);
                cell.SetGame(this);
                cell.SetScale(scale);
                if (lava)
                    cell.SetFillColor(tile_1);
                else
                    cell.SetFillColor(tile_2);
                cell.SetCoordinate(new Vector2Int(column, row));
                cell.SetPosition(position);
                cell.SetMove(null);
                // spawn checker
                if (!lava && row <= 2 || !lava && row >= size-3)
                {
                    Checker checker = Instantiate(checker_prefab, checker_board.transform);
                    checker.SetGame(this);
                    if (row <= 2)
                    {
                        checker.SetPlayer(player_1);
                    }
                    else
                    {
                        checker.SetPlayer(player_2);
                    }
                    checker.SetScale(scale);
                    checker.SetKing(false);
                    checker.SetAccentColor(accent_color);
                    checker.SetCoordinate(new Vector2Int(column, row));
                    checker.SetPosition(position);
                }
                position.x += cell_size;
                lava = !lava;
            }
            position.x = startingX;
            position.y -= cell_size;
            lava = !lava;
        }
    }
}
