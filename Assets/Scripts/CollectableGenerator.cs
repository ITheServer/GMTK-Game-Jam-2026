using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableGenerator : MonoBehaviour
{
    [SerializeField] private ShopSO shopSO;
    [SerializeField] private int coinNum;
    [SerializeField] private int timeBonusNum;
    [SerializeField] private GameObject coin;
    [SerializeField] private GameObject timeBonus;
    [SerializeField] private List<Vector3> cellsLeft = new List<Vector3>();

    public void SpawnCollectables(int gridWidth,int gridheight,int gridBorder)
    {
        cellsLeft.Clear();
        for (int x = gridBorder; x < gridWidth - gridBorder; x++)
        {
            for (int y = gridBorder; y < gridheight - gridBorder; y++)
            {
                cellsLeft.Add(new Vector3(x, y,0));
            }
        }
        for (int i = 0; i < coinNum + shopSO.coinSpawn; i++)
        {
            SpawnInEmptyCell(coin);
        }
        for (int i = 0; i < timeBonusNum + shopSO.clockSpawn; i++)
        {
            SpawnInEmptyCell(timeBonus);
        }
    }
    public void RemoveCollectables()
    {
        for (int i = 0; i < transform.childCount; i++)//destroys all children.
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
    private void SpawnInEmptyCell(GameObject collectable)
    {
        if (cellsLeft.Count > 0)
        {
            Vector3 selectedCell = cellsLeft[Random.Range(0, cellsLeft.Count)];
            cellsLeft.Remove(selectedCell);
            Instantiate(collectable, selectedCell, Quaternion.identity, transform);
        }
    }
}
