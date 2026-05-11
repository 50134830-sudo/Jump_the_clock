using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasterScript : MonoBehaviour
{
    //Valor de inicio
    public bool ValorInicio;

    //boton inicio
    public GameObject Boton;
    
    // Start is called before the first frame update
    void Start()
    {
        //ValorInicio empieza falso
        ValorInicio = false;
        Debug.Log(ValorInicio);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TruetoFalce()  
    {
         ValorInicio = true; 
         Debug.Log(ValorInicio); 
         
         Boton.SetActive(false); 
    }       
}

