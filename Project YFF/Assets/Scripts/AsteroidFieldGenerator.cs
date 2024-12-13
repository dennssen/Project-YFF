using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidFieldGenerator : MonoBehaviour
{
    public GameObject asteroidsPrefab;
    public Transform topRight;
    public Transform bottomLeft;
    [Space]
    public int fieldSize;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < fieldSize; i++)
        {
            Vector2 asteroidPosition = UtilityClass.RandomVector2(bottomLeft.position, topRight.position);
            GameObject currentAsteroid = Instantiate(asteroidsPrefab, asteroidPosition, Quaternion.identity, transform);
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
