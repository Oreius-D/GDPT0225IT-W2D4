using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Esercizio5 : MonoBehaviour
{
    public int numberToFind = 0;
    public int arraySize = 0;
    public int numberOffset = 4;

    // Start is called before the first frame update
    void Start()
    {
        int[] vettoreRicerca = new int[arraySize];

        //Popolo il vettore di numeri casuali andando con offset impostato in input
        for (int i = 0; i < arraySize; i++)
        {
            vettoreRicerca[i] = Random.Range(numberToFind - numberOffset, numberToFind + numberOffset + 1);
        }

        //Ciclo cercando il valore in input
        for (int i = 0; i < arraySize; i++)
        {
            if (vettoreRicerca[i] == numberToFind)
                Debug.Log("FOUND");

            if (vettoreRicerca[i] != numberToFind)
                Debug.Log("NOT FOUND");
        }

        //Avverto della fine delle iterazioni
        Debug.Log("Iterations Finished");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
