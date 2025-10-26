using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio2 : MonoBehaviour
{
    [SerializeField] private int[] values = new int[4];

    // Start is called before the first frame update
    void Start()
    {
        int i = 0;
        int somma = 0;

        do
        {
            somma += values[i];
            i++;

        } while (i < 4);

        Debug.Log(somma);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
