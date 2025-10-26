using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio3 : MonoBehaviour
{
    public int maxSize = 30;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < maxSize; i++) 
        {
            if (i % 3 == 0)
                Debug.Log("Fizz");

            if (i % 5 == 0)
                Debug.Log("Buzz");

            if (i % 3 == 0 && i % 5 == 0)
                Debug.Log("FizzBuzz");

            if (!(i % 3 == 0 || i % 5 == 0))
                Debug.Log(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
