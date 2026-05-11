using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kill : MonoBehaviour
{
    public MasterScript MasterScript;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (MasterScript.ValorInicio == true)
        {
            transform.Rotate(0, +1, 0);
        }
    }
}
