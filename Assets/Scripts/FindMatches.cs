using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FindMatches : MonoBehaviour
{
    private Board board;
    public List<GameObject> currentMatches= new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        board=FindFirstObjectByType<Board>();
    }
    public void FindAllMatches()
    {
        StartCoroutine(FindAllMatchesCo());
    }
    #region
    private static bool IsLineOrAreaBomb(Dot dot)
    {
        return dot.isRowBomb || dot.isColumnBomb || dot.isAdjacenBomb;
    }

    // Nếu một trong các dot của match là bomb (hàng/cột/lân cận), thêm vùng nổ của nó vào currentMatches.
    // Bomb nằm trong vùng nổ cũng được kích nổ dây chuyền; mỗi bomb chỉ xử lý một lần nên không bị đệ quy vô hạn.
    private void AddBombEffects(params Dot[] dots)
    {
        Queue<Dot> pending = new Queue<Dot>(dots);
        HashSet<Dot> processed = new HashSet<Dot>();
        while (pending.Count > 0)
        {
            Dot bomb = pending.Dequeue();
            if (bomb == null || !processed.Add(bomb) || !IsLineOrAreaBomb(bomb))
            {
                continue;
            }

            List<GameObject> area = new List<GameObject>();
            if (bomb.isRowBomb)
            {
                area.AddRange(GetRowPieces(bomb.row));
            }
            if (bomb.isColumnBomb)
            {
                area.AddRange(GetColumnPieces(bomb.column));
            }
            if (bomb.isAdjacenBomb)
            {
                area.AddRange(GetAdjancentPieces(bomb.column, bomb.row));
            }

            foreach (GameObject piece in area)
            {
                AddToListAndMatch(piece);
                Dot pieceDot = piece.GetComponent<Dot>();
                if (pieceDot != null && !processed.Contains(pieceDot))
                {
                    pending.Enqueue(pieceDot);
                }
            }
        }
    }
    #endregion
    private void AddToListAndMatch(GameObject dot)
    {
        if (!currentMatches.Contains(dot))
        {
            currentMatches.Add(dot);
        }
        dot.GetComponent<Dot>().isMatched = true;
    }
    private void GetNearByPieces(GameObject dot1, GameObject dot2, GameObject dot3)
    {
        AddToListAndMatch(dot1);
        AddToListAndMatch(dot2);
        AddToListAndMatch(dot3);
    }

    // Public để Board có thể chờ (yield return) việc tìm match xong rồi mới kiểm tra
    public IEnumerator FindAllMatchesCo()
    {
        yield return new WaitForSeconds(0.3f);
        for(int i=0;i<board.width;i++)
        {
            for(int j=0;j<board.height;j++)
            {
                GameObject currentDot = board.allDots[i, j];
                if(currentDot != null)
                {
                    Dot currentDotDot = currentDot.GetComponent<Dot>();
                    if (i>0 && i<board.width-1)
                    {
                        GameObject leftDot = board.allDots[i - 1, j];
                        GameObject rightDot = board.allDots[i + 1, j];
                        if(leftDot != null && rightDot != null)
                        {
                            Dot leftDotDot = leftDot.GetComponent<Dot>();
                            Dot rightDotDot = rightDot.GetComponent<Dot>();
                            if (leftDotDot != null && rightDotDot != null)
                            {
                                if (leftDot.tag == currentDot.tag && rightDot.tag == currentDot.tag)
                                {
                                    AddBombEffects(leftDotDot, currentDotDot, rightDotDot);

                                    GetNearByPieces(leftDot, currentDot, rightDot);
                                    //UIManager.Instance.PlaySound(UIManager.Instance.audioclipgood);
                                }
                            }
                        } 
                    }
                    if (j > 0 && j < board.height - 1)
                    {
                        GameObject upDot = board.allDots[i , j+1];
                        GameObject downDot = board.allDots[i , j-1];
                        if(upDot!=null && downDot != null)
                        {
                            Dot upDotDot = upDot.GetComponent<Dot>();
                            Dot downDotDot = downDot.GetComponent<Dot>();
                            if (upDotDot != null && downDotDot != null)
                            {
                                if (upDot.tag == currentDot.tag && downDot.tag == currentDot.tag)
                                {

                                    AddBombEffects(upDotDot, currentDotDot, downDotDot);

                                    GetNearByPieces(upDot, currentDot, downDot);
                                    //UIManager.Instance.PlaySound(UIManager.Instance.audioclipgood);
                                }
                            }
                        }
                        
                    }
                }
            }
        }
    }
    //Match
    public void MatchPiecesOfColor(string color)
    {
        for(int i=0;i<board.width;i++)
        {
            for(int j=0;j<board.height;j++)
            {
                if (board.allDots[i,j]!=null)
                {
                    if (board.allDots[i,j].tag==color)
                    {
                        board.allDots[i,j].GetComponent<Dot>().isMatched = true;    
                    }    
                }    
            }    
        }
        //UIManager.Instance.PlaySound(UIManager.Instance.audioclipBoomColor);
    }
    public void MatchAdjancentPieces(int column,int  row)
    {
        for(int i=column-1;i<=column+1;i++)
        {
            for(int j=row-1;j<=row+1;j++)
            {
                if (i >= 0 && i<board.width && j>=0 && j<board.height)
                {
                    if (board.allDots[i, j] != null)
                    {
                        board.allDots[i, j].GetComponent<Dot>().isMatched = true;
                    }
                }
            }    
            
        }
        
    }
    public void MatchColumnPieces(int column)
    {
        for(int i=0;i<board.height;i++)
        {
            if (board.allDots[column,i]!=null)
            {
                Dot dot = board.allDots[column, i].GetComponent<Dot>();
                dot.isMatched = true;
            }    
        }    
    }
    public void MatchRowPieces(int row)
    {
        for (int i = 0; i < board.width; i++)
        {
            if (board.allDots[i, row] != null)
            {
                Dot dot = board.allDots[i, row].GetComponent<Dot>();
                dot.isMatched = true;
            }
        }
    }
    //Match

    //Get
    List<GameObject> GetAdjancentPieces(int column, int row)

    {
        List<GameObject> dots = new List<GameObject>();
        for (int i = column - 1; i <= column + 1; i++)
        {
            for (int j = row - 1; j <= row + 1; j++)
            {
                if (i >= 0 && i < board.width && j >= 0 && j < board.height)
                {
                    if (board.allDots[i, j] != null)
                    {
                        dots.Add(board.allDots[i, j]);
                        board.allDots[i, j].GetComponent<Dot>().isMatched = true;
                    }
                }
            }

        }
        return dots;

    }
    private List<GameObject> GetColumnPieces(int column)

    {
        List<GameObject> dots = new List<GameObject>();
        for (int i = 0; i < board.height; i++)
        {
            if (board.allDots[column, i] != null)
            {
                Dot dot = board.allDots[column, i].GetComponent<Dot>();
                dots.Add(board.allDots[column, i]);
                dot.isMatched = true;
            }
        }

        return dots;
    }
    private List<GameObject> GetRowPieces(int row)

    {
        List<GameObject> dots = new List<GameObject>();
        for (int i = 0; i < board.width; i++)
        {
            if (board.allDots[i, row] != null)
            {
                Dot dot = board.allDots[i, row].GetComponent<Dot>();
                dots.Add(board.allDots[i, row]);
                dot.isMatched = true;
            }
        }

        return dots;
    }
    //Get
    //public void CheckBombs()
    //{
    //    if (board.currentDot != null)
    //    {
    //        if (board.currentDot.isMatched)
    //        {
    //            board.currentDot.isMatched = false;
    //            //cach 1
    //            //int typeOfBomb = Random.Range(0, 100);
    //            //if(typeOfBomb<50)
    //            //{
    //            //    //row bomd
    //            //    board.currentDot.MakeRowBomb();
    //            //}    
    //            //else if (typeOfBomb >= 50)
    //            //{
    //            //    //column bomb
    //            //    board.currentDot.MakeColumnBomb();
    //            //}
    //            //cach 2:
    //            if ((board.currentDot.SwipeAngle > -45f && board.currentDot.SwipeAngle <= 45)
    //               || (board.currentDot.SwipeAngle < -135 || board.currentDot.SwipeAngle >= 135))
    //            {
    //                board.currentDot.MakeRowBomb();
    //                //UIManager.Instance.PlaySound(UIManager.Instance.audioclipBoom);
    //            }
    //            else
    //            {
    //                board.currentDot.MakeColumnBomb();
    //                //UIManager.Instance.PlaySound(UIManager.Instance.audioclipBoom);
    //            }
    //        }
    //    }
    //    else if (board.currentDot.otherDot != null)
    //    {
    //        Dot otherDot = board.currentDot.otherDot.GetComponent<Dot>();
    //        if (otherDot.isMatched)
    //        {
    //            otherDot.isMatched = false;
    //            //cach 1
    //            //int typeOfBomb = Random.Range(0, 100);
    //            //if (typeOfBomb < 50)
    //            //{
    //            //    //row bomd
    //            //    otherDot.MakeRowBomb();
    //            //}
    //            //else if (typeOfBomb >= 50)
    //            //{
    //            //    //column bomb
    //            //    otherDot.MakeColumnBomb();
    //            //}
    //            //cach 2:
    //            if ((board.currentDot.SwipeAngle > -45f && board.currentDot.SwipeAngle <= 45)
    //                || (board.currentDot.SwipeAngle < -135 || board.currentDot.SwipeAngle >= 135))
    //            {
    //                otherDot.MakeRowBomb();
    //                //UIManager.Instance.PlaySound(UIManager.Instance.audioclipBoom);
    //            }
    //            else
    //            {
    //                otherDot.MakeColumnBomb();
    //                //UIManager.Instance.PlaySound(UIManager.Instance.audioclipBoom);
    //            }

    //        }
    //    }
    //}
}
