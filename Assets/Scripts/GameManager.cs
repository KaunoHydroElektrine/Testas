using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<GameObject> spawnables;
    int spawnCount = 4;
    public int asteroidCount = 0;
    public int AsteroidCount // property
    {
        get { return asteroidCount; } // get method
        set { asteroidCount = value; } // set method
    }

    private void Update()
    {
        if(asteroidCount == 0)
        {
            spawnCount++;
            for (int i = 0; i < spawnCount; i++)
            {
                Instantiate(spawnables[0]);
                Debug.Log("created asteroid");
            }
            asteroidCount = spawnCount;
        }
    }
}
