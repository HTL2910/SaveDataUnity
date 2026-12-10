using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public enum GameStates
{
    Wait,
    Move,
    Win,
    Lose,
    Pause
}
public enum TileKind
{
    Breakable,
    Blank,
    Normal
}
[System.Serializable]
public class TileType
{
    public int x;
    public int y;
    public TileKind tileKind;
}

public class Board : MonoBehaviour
{
    [Header("Scriptsable Object Stuff")]
    public World world;
    public int level;

    private FindMatches findMatches;
    public GameStates currentStates = GameStates.Move;
    [Header("Board Dimensions")]
    //public GameObject[] alldotsUse;
    public GameObject[] dots;
    #region
    public int width;
    public int height;
    public int offSets;
    public GameObject destroyEffect;
    public GameObject tilePrefab;
    public TileType[] boardLayout;
    private bool[,] blankSpaces;
    public GameObject[,] allDots;
    public Dot currentDot;
    public BackgroundTitle[,] breakableTiles;
    public GameObject breakableTilePrefabs;
    private ScoreManager scoreManager;
    private GoalsManager goalsManager;
    public int basePieceValue = 20;
    private int streakValue=1;
    public float refillDelay = 0.5f;

    public int[] scoreGoal;

    public TextMeshProUGUI levelText;
    public GameObject panelItem;
    private ItemManager itemManager;
    private EndGameManager endGameManager;
    // true khi đang xử lý một chuỗi xoá/rơi/combo
    private bool isResolving;
    public bool IsGameOver => currentStates == GameStates.Win || currentStates == GameStates.Lose;
    #endregion
    private void Awake()
    {
        if (PlayerPrefs.HasKey("Current Level"))
        {
            level = PlayerPrefs.GetInt("Current Level");
        }
        levelText.text = "LEVEL: "+(level+1).ToString();
        if (world != null)
        {
            if (level < world.levels.Length)
            {
                if (world.levels[level] != null)
                {
                    width = world.levels[level].width;
                    height = world.levels[level].height;
                    dots = world.levels[level].dots;
                    scoreGoal = world.levels[level].scoreGoal;
                    boardLayout = world.levels[level].boardLayout;

                }
            }
        }
    }
   
    private void Start()
    {
        breakableTiles=new BackgroundTitle[width,height];
        findMatches= FindFirstObjectByType<FindMatches>();
        itemManager = FindFirstObjectByType<ItemManager>();
        goalsManager = FindFirstObjectByType<GoalsManager>();
        scoreManager=FindFirstObjectByType<ScoreManager>();
        endGameManager = FindFirstObjectByType<EndGameManager>();
        blankSpaces = new bool[width, height];
        allDots= new GameObject[width, height];
        SetUp();
        currentStates = GameStates.Pause;
    }
   
    public void GenerateBlankSpaces()//Start
    {
        for(int i=0;i<boardLayout.Length;i++)
        {
            if (boardLayout[i].tileKind == TileKind.Blank)
            {
                blankSpaces[boardLayout[i].x, boardLayout[i].y] = true;
            }
        }
    }
    public void GenerateBreakableTiles()//Start
    {
        for (int i = 0; i < boardLayout.Length; i++)
        {
            if (boardLayout[i].tileKind == TileKind.Breakable)
            {
                Vector2 tempPosition = new Vector2(boardLayout[i].x, boardLayout[i].y);

                GameObject tile=Instantiate(breakableTilePrefabs,tempPosition,Quaternion.identity);
                tile.transform.parent = this.transform;
                breakableTiles[boardLayout[i].x, boardLayout[i].y] = tile.GetComponent<BackgroundTitle>();
            }
        }
    }
    private void InitBoardGame()//Start
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (!blankSpaces[i, j])
                {
                    Vector2 tempPosition = new Vector2(i, j + offSets);
                    Vector2 tilePosition = new Vector2(i, j);
                    GameObject backGroundTiles = Instantiate(tilePrefab, tilePosition, Quaternion.identity) as GameObject;
                    backGroundTiles.transform.parent = this.transform;
                    backGroundTiles.name = "(" + i + "," + j + ")";
                    int dotToUse = Random.Range(0, dots.Length);
                    int maxInteration = 0;
                    while (MatchesAt(i, j, dots[dotToUse]) && maxInteration < 100)
                    {
                        dotToUse = Random.Range(0, dots.Length);
                        maxInteration++;
                    }
                    maxInteration = 0;
                    GameObject dot = Instantiate(dots[dotToUse], tempPosition, Quaternion.identity);
                    dot.GetComponent<Dot>().row = j;
                    dot.GetComponent<Dot>().column = i;

                    dot.transform.parent = transform;
                    dot.name = "(" + i + "," + j + ")";
                    allDots[i, j] = dot;
                }

            }
        }
    }
    private void SetUp()//Start
    {
        GenerateBlankSpaces();
        GenerateBreakableTiles();
        InitBoardGame();
    }

   
    //check 3 dot similar in row and column
    private bool MatchesAt(int column, int row, GameObject piece)//Start
    {
        if (column > 1 && row > 1)
        {
            if (allDots[column-1,row]!=null && allDots[column - 2, row] != null)
            {
                if (allDots[column - 1, row].tag == piece.tag && allDots[column - 2, row].tag == piece.tag)
                {
                    return true;
                }
            }
            if (allDots[column, row - 1] != null && allDots[column, row - 2] != null)
            {
                if (allDots[column, row - 1].tag == piece.tag && allDots[column, row - 2].tag == piece.tag)

                {
                    return true;
                }
            }
            
        }
        else if(column<=1 || row<=1)
        {
            if (row > 1)
            {
                if (allDots[column, row - 1] != null && allDots[column, row - 2] != null)
                {
                    if (allDots[column, row - 1].tag == piece.tag && allDots[column, row - 2].tag == piece.tag)
                    {
                        return true;
                    }
                }
            }
            if (column > 1)
            {
                if (allDots[column - 1, row] != null && allDots[column - 2, row] != null)
                {
                    if (allDots[column - 1, row].tag == piece.tag && allDots[column - 2, row].tag == piece.tag)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
    //check to create bomb col and color adjacent
    private int ColumnOrRow()
    {
        List<GameObject> matchCopy=findMatches.currentMatches as List<GameObject>;
        for(int i = 0; i < matchCopy.Count; i++)
        {
            Dot thisDot = matchCopy[i].GetComponent<Dot>();
            int column = thisDot.column;
            int row=thisDot.row;
            int columnMatch = 0;
            int rowMatch = 0;

            for(int j = 0; j < matchCopy.Count; j++)
            {
                Dot nextDot = matchCopy[j].GetComponent<Dot>();
                if (nextDot == thisDot)
                {
                    continue;
                }
                if(nextDot.column==thisDot.column &&
                    nextDot.CompareTag(thisDot.tag))
                {
                    columnMatch++;
                }
                if (nextDot.row == thisDot.row &&
                   nextDot.CompareTag(thisDot.tag))
                {
                    rowMatch++;
                }
            }
            //return 3 if column and row match
            //return 2 if adjacent
            //return 1 if color bomb
            if(columnMatch==4 || rowMatch == 4)
            {
                return 1;
            }
            if(columnMatch==2 && rowMatch == 2)
            {
                return 2;
            }
            if(columnMatch == 3 || rowMatch == 3)
            {
                return 3;
            }

        }
        
        return 0;
        #region
        //int numberHorizontal = 0;
        //int numberVertical = 0;
        //Dot firstPiece = findMatches.currentMatches[0].GetComponent<Dot>();
        //if (firstPiece != null)
        //{
        //    foreach(GameObject currentPieces in findMatches.currentMatches)
        //    {
        //        Dot dot = currentPieces.GetComponent<Dot>();
        //        if (dot.row == firstPiece.row)
        //        {
        //            numberHorizontal++;
        //        }
        //        if(dot.column==firstPiece.column)
        //        {
        //            numberVertical++;
        //        }    
        //    }    
        //}
        //return (numberVertical == 5 || numberHorizontal == 5);
        #endregion
    }
   
    //Make bomb
    // Chọn dot sẽ biến thành bomb: dot người chơi vuốt nếu nó nằm trong match, nếu không thì dot bị đổi chỗ.
    private Dot GetBombTarget()
    {
        if (currentDot == null)
        {
            return null;
        }
        if (currentDot.isMatched)
        {
            return currentDot;
        }
        if (currentDot.otherDot != null)
        {
            Dot otherDot = currentDot.otherDot.GetComponent<Dot>();
            if (otherDot != null && otherDot.isMatched)
            {
                return otherDot;
            }
        }
        return null;
    }

    private static bool IsBomb(Dot dot)
    {
        return dot.isColorBomb || dot.isAdjacenBomb || dot.isColumnBomb || dot.isRowBomb;
    }

    // Chỉ gọi MỘT lần cho mỗi nước đi của người chơi, trước khi xoá các dot đã match.
    private void CheckToMakeBombs()
    {
        findMatches.currentMatches.RemoveAll(dot => dot == null);
        if (findMatches.currentMatches.Count <= 3)
        {
            return;
        }

        int typeOfMatch = ColumnOrRow();
        if (typeOfMatch == 0)
        {
            return;
        }

        Dot target = GetBombTarget();
        // Dot đã là bomb thì để nó nổ, không biến nó thành bomb khác
        if (target == null || IsBomb(target))
        {
            return;
        }

        target.isMatched = false;
        switch (typeOfMatch)
        {
            case 1:
                target.MakeColorBomb();
                break;
            case 2:
                target.MakeAdjacenBomb();
                break;
            case 3:
                if (Random.Range(0, 2) == 0)
                {
                    target.MakeColumnBomb();
                }
                else
                {
                    target.MakeRowBomb();
                }
                break;
        }
    }

    private void DestroyMatchesAt(int column, int row)//Xóa Dot ơ vị tri col and row
    {
        GameObject dotObject = allDots[column, row];
        if (dotObject == null || !dotObject.GetComponent<Dot>().isMatched)
        {
            return;
        }

        if (breakableTiles[column, row] != null)
        {
            breakableTiles[column, row].TakeDamage(1);
            if (breakableTiles[column, row].hitPoints <= 0)
            {
                breakableTiles[column, row] = null;
            }
        }
        if (goalsManager != null)
        {
            goalsManager.CompareGoal(dotObject.tag);
            goalsManager.UpdateGoal();
        }
        GameObject particle = Instantiate(destroyEffect, dotObject.transform.position, Quaternion.identity);
        UIManager.Instance.PlaySound(UIManager.Instance.audioclipgood);
        Destroy(particle, 0.5f);
        Destroy(dotObject);
        scoreManager.IncreaseScore(basePieceValue * streakValue);
        allDots[column, row] = null;
    }

    private void DestroyMatchedDots()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                DestroyMatchesAt(i, j);
            }
        }
        findMatches.currentMatches.Clear();
    }

    // Gọi khi người chơi vừa đi một nước có match. Cả chuỗi combo được xử lý trong một coroutine duy nhất.
    public void DestroyMatches()
    {
        if (isResolving)
        {
            Debug.LogWarning("DestroyMatches bị gọi khi bàn cờ đang xử lý combo, bỏ qua.");
            return;
        }
        StartCoroutine(ResolveBoardCo());
    }

    private IEnumerator ResolveBoardCo()
    {
        isResolving = true;

        // Phải chạy trước lần yield đầu tiên: Dot.HandleMoveOutcome xoá otherDot ngay sau khi gọi DestroyMatches
        CheckToMakeBombs();
        // Combo rơi xuống sau đó không được tạo bomb ở vị trí của nước đi cũ
        currentDot = null;

        do
        {
            DestroyMatchedDots();
            yield return CollapseColumnsCo();
            yield return new WaitForSeconds(0.5f * refillDelay);
            RefillBoard();
            yield return findMatches.FindAllMatchesCo();
            if (MatchesInBoard())
            {
                streakValue++;
            }
        } while (MatchesInBoard());

        findMatches.currentMatches.Clear();
        streakValue = 1;

        if (IsDeadLocked())
        {
            yield return ShuffleBoard();
        }

        isResolving = false;

        // Chỉ kiểm tra hết lượt khi bàn cờ đã dừng hẳn, để nước cuối vẫn có thể thắng
        if (endGameManager != null)
        {
            endGameManager.OnBoardSettled();
        }
        if (!IsGameOver)
        {
            currentStates = GameStates.Move;
        }
    }

    // Kéo các dot rơi xuống ô trống bên dưới và cập nhật allDots ngay lập tức
    private IEnumerator CollapseColumnsCo()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (!blankSpaces[i, j] && allDots[i, j] == null)
                {
                    for (int k = j + 1; k < height; k++)
                    {
                        if (allDots[i, k] != null)
                        {
                            allDots[i, j] = allDots[i, k];
                            allDots[i, j].GetComponent<Dot>().row = j;
                            allDots[i, k] = null;
                            break;
                        }
                    }
                }
            }
        }
        yield return new WaitForSeconds(0.4f);
    }

    private void RefillBoard()
    {
        for(int i=0;i<width;i++)
        {
            for(int j=0;j<height;j++)
            {
                if (allDots[i,j]== null && !blankSpaces[i,j])
                {
                    Vector2 tempPos = new Vector2(i, j+offSets);
                    int dotToUse = Random.Range(0, dots.Length);
                    int maxIterations = 0;
                    while (MatchesAt(i, j, dots[dotToUse])&& maxIterations<100)
                    {
                        maxIterations++;
                        dotToUse = Random.Range(0, dots.Length);
                    }
                    GameObject piece = Instantiate(dots[dotToUse], tempPos, Quaternion.identity);
                    allDots[i, j] = piece;
                    piece.GetComponent<Dot>().row = j;
                    piece.GetComponent<Dot>().column = i;
                }
            }
        }
    }
    private bool MatchesInBoard()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    if (allDots[i, j].GetComponent<Dot>().isMatched)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public void SwitchPieces(int column,int row,Vector2 direction)
    {
        GameObject holder = allDots[column + (int)direction.x, row + (int)direction.y];
        allDots[column + (int)direction.x, row + (int)direction.y] = allDots[column, row];

        allDots[column,row]= holder;
    }
    private bool CheckForMatches()
    {
        for(int i=0;i<width;i++)
        {
            for(int j=0;j<height;j++)
            {
                if (allDots[i, j] != null)
                {
                    if (i < width -2)
                    {
                        if (allDots[i + 1, j] != null && allDots[i + 2, j] != null)
                        {
                            if (allDots[i + 1, j].tag == allDots[i, j].tag &&
                                allDots[i + 2, j].tag == allDots[i, j].tag)
                            {
                                return true;
                            }
                        }
                    }
                    if (j < height - 2)
                    {
                        if (allDots[i, j + 1] != null && allDots[i, j + 2] != null)
                        {
                            if (allDots[i, j + 1].tag == allDots[i, j].tag &&
                                allDots[i, j + 2].tag == allDots[i, j].tag)
                            {
                                return true;
                            }
                        }
                    }
                }
               
            }    
        }
        return false;
    }
    public bool SwitchAndCheck(int column,int row,Vector2 direction)
    {
        SwitchPieces(column,row,direction);
        if (CheckForMatches())
        {
            SwitchPieces(column, row,direction);
            return true;
        }
        SwitchPieces(column, row, direction);
        return false;
    }
    private bool IsDeadLocked()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    if (i < width - 1)
                    {
                        if (SwitchAndCheck(i, j, Vector2.right))
                        {
                            return false;
                        }
                    }
                    if (j < height - 1)
                    {
                        if(SwitchAndCheck(i, j, Vector2.up))
                        {
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
    public IEnumerator ShuffleBoard()
    {
        yield return new WaitForSeconds(0.5f);
        List<GameObject> newBoard = new List<GameObject>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    newBoard.Add(allDots[i, j]);
                }
            }
        }
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (!blankSpaces[i, j])
                {
                    int pieceToUse = Random.Range(0, newBoard.Count);
                    int maxInteration = 0;
                    while (MatchesAt(i, j, newBoard[pieceToUse]) && maxInteration < 100)
                    {
                        pieceToUse = Random.Range(0,newBoard.Count);
                        maxInteration++;
                    }
                    Dot piece = newBoard[pieceToUse].GetComponent<Dot>();
                    maxInteration = 0;
                    piece.column = i;
                    piece.row = j;
                    allDots[i, j] = newBoard[pieceToUse];
                    newBoard.Remove(newBoard[pieceToUse]);
                }
            }
        }
        if (IsDeadLocked())
        {
            yield return ShuffleBoard();
        }
    }
    #region
    //code Button
    private enum ItemBombType
    {
        Color,
        Adjacen,
        Column,
        Row
    }

    // Lấy ngẫu nhiên một dot chưa phải bomb, bỏ qua ô trống. Trả về null nếu không còn dot hợp lệ.
    private Dot GetRandomDotWithoutBomb()
    {
        List<Dot> candidates = new List<Dot>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allDots[i, j] != null)
                {
                    Dot dot = allDots[i, j].GetComponent<Dot>();
                    if (dot != null && !IsBomb(dot))
                    {
                        candidates.Add(dot);
                    }
                }
            }
        }
        if (candidates.Count == 0)
        {
            return null;
        }
        return candidates[Random.Range(0, candidates.Count)];
    }

    private static int GetItemCount(GameData data, ItemBombType type)
    {
        switch (type)
        {
            case ItemBombType.Color: return data.countColorBomb;
            case ItemBombType.Adjacen: return data.countAdjacenBomb;
            case ItemBombType.Column: return data.countColumnBomb;
            default: return data.countRowBomb;
        }
    }

    private static void DecreaseItemCount(GameData data, ItemBombType type)
    {
        switch (type)
        {
            case ItemBombType.Color: data.countColorBomb--; break;
            case ItemBombType.Adjacen: data.countAdjacenBomb--; break;
            case ItemBombType.Column: data.countColumnBomb--; break;
            default: data.countRowBomb--; break;
        }
    }

    private GameObject GetItemButton(ItemBombType type)
    {
        switch (type)
        {
            case ItemBombType.Color: return itemManager.colorButton;
            case ItemBombType.Adjacen: return itemManager.adjacenButton;
            case ItemBombType.Column: return itemManager.columnButton;
            default: return itemManager.rowButton;
        }
    }

    private void UseItemBomb(ItemBombType type)
    {
        GameManager gameManager = GameManager.instance;
        // Không có GameManager (chạy thẳng scene Main để test) thì item được dùng miễn phí
        bool hasItem = gameManager == null || GetItemCount(gameManager.gameData, type) > 0;
        Dot target = hasItem ? GetRandomDotWithoutBomb() : null;
        if (target == null)
        {
            GetItemButton(type).GetComponent<CountBombButton>().Error();
            return;
        }

        switch (type)
        {
            case ItemBombType.Color: target.MakeColorBomb(); break;
            case ItemBombType.Adjacen: target.MakeAdjacenBomb(); break;
            case ItemBombType.Column: target.MakeColumnBomb(); break;
            default: target.MakeRowBomb(); break;
        }

        if (gameManager != null)
        {
            DecreaseItemCount(gameManager.gameData, type);
            itemManager.GetDataAll();
            gameManager.SaveGameData();
        }
    }

    public void CreateColorBomb()
    {
        UseItemBomb(ItemBombType.Color);
    }

    public void CreateAdjacenBomb()
    {
        UseItemBomb(ItemBombType.Adjacen);
    }

    public void CreateColumnBomb()
    {
        UseItemBomb(ItemBombType.Column);
    }

    public void CreateRowBomb()
    {
        UseItemBomb(ItemBombType.Row);
    }

    #endregion
    
    //public void ActivePanelItem()
    //{
    //    panelItem.SetActive(true);
    //    StartCoroutine(DeactivePanelItem());
    //}
    //public IEnumerator DeactivePanelItem()
    //{
    //    yield return new WaitForSeconds(1f);
    //    panelItem.SetActive(false);
    //}
}
