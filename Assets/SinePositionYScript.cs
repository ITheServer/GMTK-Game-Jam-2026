using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SinePositionYScript : MonoBehaviour
{
    [SerializeField] private float strength;
    [SerializeField] private float frequency;
    [SerializeField] private float timeAlive;
    [SerializeField] private float displacement;
    [SerializeField] private Vector2 startPos;
    [SerializeField] private bool randomiseStart;
    // Update is called once per frame
    private void Start()
    {
        //test comment
        startPos = transform.position;
        if (randomiseStart)
        {
            timeAlive = Random.Range(0f, 10f);
        }
    }
    void Update()
    {
        timeAlive += Time.deltaTime;
        displacement = Mathf.Sin(timeAlive * frequency) * strength;
        transform.position = new Vector3(startPos.x, startPos.y + displacement);

    }
}
