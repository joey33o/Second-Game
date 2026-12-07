using UnityEngine;
using System;

public class Rotator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  

    // Update is called once per frame
    void Update()
    {
        if(gameObject.CompareTag("Spell"))
        {
            transform.Rotate (new Vector3 (0, 90, 0) * Time.deltaTime);
        }
        else{

            transform.Rotate (new Vector3 (15, 30, 45) * Time.deltaTime);
        
    }
    }

}