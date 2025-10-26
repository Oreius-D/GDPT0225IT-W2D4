using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio4 : MonoBehaviour
{

    public int amount = 0;
    public int startNumber = 0;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < amount; i++)
        {
            Debug.Log(startNumber + i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
