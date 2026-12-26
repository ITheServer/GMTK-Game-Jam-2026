using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [SerializeField] private MazeCell mazeCellPrefab;
    [SerializeField] private ShopSO shopSO;

    [SerializeField] private int mazeWidth;
    [SerializeField] private int mazeHeight;
    [SerializeField] private MazeCell[,] mazeGrid;
    [SerializeField] private int mazeBorder;
    [SerializeField] private float cellSize;
    [SerializeField] private CollectableGenerator collectableGenerator;
    [SerializeField] private GameObject exit;
    [SerializeField] private int cellsVisited = 0;

    [SerializeField] private CountDownController countDownController;

    private void Start()
    {
        shopSO.currentRound = 1;
        shopSO.money = 0;
        shopSO.moveSpeed = 0;
        shopSO.coinSpawn = 0;
        shopSO.clockSpawn = 0;
        shopSO.countdown = 0;
        shopSO.clockSeconds = 0;
        shopSO.coinSeconds = 0;
        shopSO.coinMoney = 0;
        shopSO.clockMoney = 0;
        shopSO.timeOnLastClock = 0;
        shopSO.moneyOnLastCoin = 0;
        shopSO.clocksAtStart = 0;
        shopSO.timeForChipsAtStart = 0;
        shopSO.freeRerolls = 0;

        shopSO.clocksCollected = 0;
        shopSO.coinsCollected = 0;
        StartCoroutine(StartGeneration());
    }

    // Start is called before the first frame update
    public IEnumerator StartGeneration()
    {
        for (int i = 0; i < transform.childCount; i++)//destroys all previous cells.
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        cellsVisited = 0;
        mazeGrid = new MazeCell[mazeWidth, mazeHeight];
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                mazeGrid[x, y] = Instantiate(mazeCellPrefab, new Vector3(x * cellSize, y * cellSize, 0), Quaternion.identity,transform);
            }
        }
        if (mazeBorder > 0)
        {
            for (int x = 0; x < mazeWidth; x++)
            {
                for (int y = 0; y < mazeHeight; y++)
                {
                    if (x < mazeBorder || x >= mazeWidth - mazeBorder || y < mazeBorder || y >= mazeHeight - mazeBorder)
                    {
                        mazeGrid[x, y].Border();
                    }
                    
                }
            }
        }
        collectableGenerator.SpawnCollectables(mazeWidth, mazeHeight, mazeBorder);
        yield return GenerateMaze(null, mazeGrid[mazeBorder, mazeBorder]);//makes sure generation starts in maze and not border
    }

    private MazeCell GetNextUnvisitedCell(MazeCell currentCell)
    {
        var unvisitedCells = GetUnvisitedCells(currentCell);
        return unvisitedCells.OrderBy(_ => Random.Range(1, 10)).FirstOrDefault();
    }
    private IEnumerable<MazeCell> GetUnvisitedCells(MazeCell currentCell)//returns next cell to visit
    {
        int x = (int)currentCell.transform.position.x;
        int y = (int)currentCell.transform.position.y;
        if (x + cellSize < mazeWidth)//right
        {
            var cellToRight = mazeGrid[x + 1, y];
            if (cellToRight.IsVisited == false)
            {
                yield return cellToRight;
            }
        }
        if (x - cellSize >= 0)//left
        {
            var cellToLeft = mazeGrid[x - 1, y];
            if (cellToLeft.IsVisited == false)
            {
                yield return cellToLeft;
            }
        }
        if (y + cellSize < mazeHeight)//top
        {
            var cellToTop = mazeGrid[x, y + 1];
            if (cellToTop.IsVisited == false)
            {
                yield return cellToTop;
            }
        }
        if (y - cellSize >= 0)//Bottom
        {
            var cellToBottom = mazeGrid[x, y - 1];
            if (cellToBottom.IsVisited == false)
            {
                yield return cellToBottom;
            }
        }

    }
    private IEnumerator GenerateMaze(MazeCell previousCell, MazeCell currentCell)
    {
        currentCell.Visit();
        ClearWalls(previousCell, currentCell);
        yield return new WaitForSeconds(0.03f);

        MazeCell nextCell;

        do
        {
            Debug.Log("Total Cells traveled");
            nextCell = GetNextUnvisitedCell(currentCell);

            if (nextCell != null)
            {
                cellsVisited++;
                yield return GenerateMaze(currentCell, nextCell);
                Debug.Log("Cells Visited (Excludes first)");
                
            }
            if (cellsVisited == (mazeHeight - (mazeBorder * 2)) * (mazeWidth - (mazeBorder * 2)) - 1)//end of long
            {
                shopSO.exitPos = new Vector3(currentCell.transform.position.x, currentCell.transform.position.y, 0);
                cellsVisited++;//prevents multiple exits
                Instantiate(exit, new Vector3(currentCell.transform.position.x, currentCell.transform.position.y, 0), Quaternion.identity);
                countDownController.StartCountDown();
                //starts countdown
            }
        } while (nextCell != null);
    }
    private void ClearWalls(MazeCell previousCell, MazeCell currentCell)
    {
        if (previousCell == null)
        {
            return;
        }
        if (previousCell.transform.position.x < currentCell.transform.position.x)//right
        {
            previousCell.ClearRightWall();
            currentCell.ClearLeftWall();
            return;
        }
        if (previousCell.transform.position.x > currentCell.transform.position.x)//left
        {
            previousCell.ClearLeftWall();
            currentCell.ClearRightWall();
            return;
        }
        if (previousCell.transform.position.y < currentCell.transform.position.y)//up
        {
            previousCell.ClearTopWall();
            currentCell.ClearBottomWall();
            return;
        }
        if (previousCell.transform.position.y > currentCell.transform.position.y)//down
        {
            previousCell.ClearBottomWall();
            currentCell.ClearTopWall();
            return;
        }
    }
}
