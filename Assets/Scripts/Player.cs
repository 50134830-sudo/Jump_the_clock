using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public MasterScript MasterScript;

    private Rigidbody rb;

    void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

    void Update()
    {
        if(MasterScript.ValorInicio == true)
        {
            if(Input.GetKeyDown(KeyCode.UpArrow) && transform.position.y  < 0.1f)
            {
                rb.AddForce(Vector3.up * 8f, ForceMode.Impulse);
            }
        }
    }
}