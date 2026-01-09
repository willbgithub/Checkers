using System.Collections.Generic;
using System.Linq;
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
    private const int SIZE = 8;
    private const float CELL_SIZE = 120f;

    private Player active_player, starting_player;
    private Checker selected_checker;
    private Cell[,] cells = new Cell[SIZE, SIZE];
    private List<Checker> checkers = new List<Checker>();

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
    public void SetTurn(Player player)
    {
        active_player = player;
        if (active_player == player_1)
        {
            player_panel_1.SetActive();
            player_panel_2.SetActive(false);
        }
        else
        {
            player_panel_2.SetActive();
            player_panel_1.SetActive(false);
        }
    }
    public void Restart()
    {
        ClearCheckers();
        ClearMoves();
        selected_checker = null;
        SpawnCheckers();
        if (starting_player == player_1)
        {
            starting_player = player_2;
        }
        else
        {
            starting_player = player_1;
        }
        SetTurn(starting_player);
    }
    public void OnCellPointerEnter(Cell cell)
    {

    }
    public void OnCellPointerExit(Cell cell)
    {

    }
    public void OnCellPointerClick(Cell cell)
    {
        if (cell.GetMove() != null)
        {
            ExecuteMove(cell.GetMove());
        }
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
            
            // Unselect previous checker
            if (selected_checker)
            {
                selected_checker.Glow(0);
                ClearMoves();
            }
            // Select checker
            checker.Glow(2);
            selected_checker = checker;
            CalculateMoves(checker);
        }
    }
    public void CalculateMoves(Checker checker)
    {
        
        List<Vector2Int> valid_directions = new List<Vector2Int>();
        // South
        if (checker.IsKing() || checker.GetPlayer() == player_1)
        {
            valid_directions.Add(new Vector2Int(-1, 1));
            valid_directions.Add(new Vector2Int(1, 1));
        }
        // North
        if (checker.IsKing() || checker.GetPlayer() == player_2)
        {
            valid_directions.Add(new Vector2Int(-1, -1));
            valid_directions.Add(new Vector2Int(1, -1));
        }
        for (int i = 0; i < valid_directions.Count; i++)
        {
            Vector2Int direction = valid_directions[i], coordinate = checker.GetCoordinate() + direction;
            if (!IsValidCoordinate(coordinate))
            {
                continue;
            }
            Move move = new();
            move.SetChecker(checker);
            move.SetStartCoordinate(checker.GetCoordinate());
            move.SetStartPosition(checker.GetPosition());
            // Cell is empty; valid spot
            if (!cells[coordinate.x, coordinate.y].GetOccupant())
            {
                move.SetEndCoordinate(coordinate);
                move.SetEndPosition(cells[coordinate.x, coordinate.y].GetPosition());
                cells[coordinate.x, coordinate.y].SetMove(move);
            }
            // Cell has enemy checker; check for jump
            else if (cells[coordinate.x, coordinate.y].GetOccupant().GetPlayer() != active_player)
            {
                move.SetTarget(cells[coordinate.x, coordinate.y].GetOccupant());
                coordinate += direction;
                if (!IsValidCoordinate(coordinate))
                {
                    continue;
                }
                if (!cells[coordinate.x, coordinate.y].GetOccupant())
                {
                    move.SetEndCoordinate(coordinate);
                    move.SetEndPosition(cells[coordinate.x, coordinate.y].GetPosition());
                    cells[coordinate.x, coordinate.y].SetMove(move);
                }
            }
        }
    }
    public void ClearMoves()
    {
        for (int row = 0; row < SIZE; row++)
        {
            for (int column = 0; column < SIZE; column++)
            {
                cells[column, row].SetMove(null);
            }
        }
    }
    public void ClearCheckers()
    {
        for (int row = 0; row < SIZE; row ++)
        {
            for (int column = 0; column < SIZE; column++)
            {
                if (cells[column, row].GetOccupant())
                {
                    Destroy(cells[column, row].GetOccupant().gameObject);
                    cells[column, row].Occupy(null);
                }
            }
        }
    }
    public void ExecuteMove(Move move)
    {
        ClearMoves();
        move.GetChecker().SetCoordinate(move.GetEndCoordinate());
        move.GetChecker().SetPosition(move.GetEndPosition());
        move.GetChecker().Glow(0);
        cells[move.GetStartCoordinate().x, move.GetStartCoordinate().y].Occupy(null);
        cells[move.GetEndCoordinate().x, move.GetEndCoordinate().y].Occupy(move.GetChecker());
        // Kill target
        if (move.GetTarget())
        {
            Destroy(move.GetTarget().gameObject);
        }
        // King
        if (!move.GetChecker().IsKing() && (move.GetEndCoordinate().y == 0) || (move.GetEndCoordinate().y == SIZE-1))
        {
            move.GetChecker().SetKing();
        }
        SwapTurn();
    }
    public bool IsValidCoordinate(Vector2Int coordinate)
    {
        return coordinate.x >= 0 && coordinate.x < SIZE && coordinate.y >= 0 && coordinate.y < SIZE;
    }
    // Setup
    void Start()
    {
        PlayerSetup();
        GenerateCellBoard();
        SpawnCheckers();
    }
    void PlayerSetup()
    {
        player_panel_1.checker.SetCosmetic();
        player_panel_2.checker.SetCosmetic();
        player_panel_1.checker.SetAccentColor(accent_color);
        player_panel_2.checker.SetAccentColor(accent_color);
        player_panel_1.SetPlayer(player_1);
        player_panel_2.SetPlayer(player_2);
        starting_player = settings.starting_player;
        if (starting_player == player_1)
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
    void GenerateCellBoard()
    {
        cell_board.GetComponent<GridLayoutGroup>().cellSize = new Vector2(CELL_SIZE, CELL_SIZE);
        cell_board.GetComponent<GridLayoutGroup>().constraintCount = SIZE;
        bool lava = true;
        float startingX = -(CELL_SIZE * SIZE / 2) + (CELL_SIZE / 2), scale = CELL_SIZE / 100;
        Vector2 position = new Vector2(startingX, (CELL_SIZE * SIZE / 2) - (CELL_SIZE / 2));
        for (int row = 0; row < SIZE; row++)
        {
            for (int column = 0; column < SIZE; column++)
            {
                // spawn cell
                Cell cell = Instantiate(cell_prefab, cell_board.transform);
                cells[column, row] = cell;
                cell.SetGame(this);
                cell.SetScale(scale);
                if (lava)
                    cell.SetFillColor(tile_1);
                else
                    cell.SetFillColor(tile_2);
                cell.SetCoordinate(new Vector2Int(column, row));
                cell.SetPosition(position);
                cell.SetMove(null);
                position.x += CELL_SIZE;
                lava = !lava;
            }
            position.x = startingX;
            position.y -= CELL_SIZE;
            lava = !lava;
        }
    }
    void SpawnCheckers()
    {
        bool lava = true;
        float startingX = -(CELL_SIZE * SIZE / 2) + (CELL_SIZE / 2), scale = CELL_SIZE / 100;
        Vector2 position = new Vector2(startingX, (CELL_SIZE * SIZE / 2) - (CELL_SIZE / 2));
        for (int row = 0; row < SIZE; row++)
        {
            for (int column = 0; column < SIZE; column++)
            {
                if (!lava && row <= 2 || !lava && row >= SIZE - 3)
                {
                    Checker checker = Instantiate(checker_prefab, checker_board.transform);
                    checkers.Add(checker);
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
                    cells[column, row].Occupy(checker);
                    checker.SetPosition(position);
                }
                lava = !lava;
                position.x += CELL_SIZE;
            }
            position.x = startingX;
            position.y -= CELL_SIZE;
            lava = !lava;
        }
    }
}
