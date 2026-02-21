using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMidScript : MonoBehaviour
{
    public LogicScript logic;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        logic.addScore(1);
    }
}


//make sure to write script that gives bonus points after certain distance. i.e add 5 points to the score after going through 20 spawns.
//difficulties also include increasing spawn speed after spmetime and also increasing random spawns after some time.