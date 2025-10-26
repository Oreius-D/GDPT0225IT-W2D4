using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio1 : MonoBehaviour
{
    public int num = 0;
    public int index = 0;

    // Start is called before the first frame update
    void Start()
    {
        if (index == 0)
            Debug.Log("Con index 0 il ciclo non viene eseguito");

        while(index > 0)
        {
            num++;
            Debug.Log("Valore di num: " + num);
            index--;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
