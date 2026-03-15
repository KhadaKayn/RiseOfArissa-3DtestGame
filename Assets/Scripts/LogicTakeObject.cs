using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicTakeObject : MonoBehaviour
{
    
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(1)) 
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitinfo;
            
            if (Physics.Raycast(ray, out hitinfo))
            {
                if (hitinfo.collider.gameObject.tag == "Objeto" && hitinfo.collider.gameObject.GetComponent<LogicObjeto>().destroyObject == true)
                {
                    Debug.Log(hitinfo.collider.gameObject.tag);
                    hitinfo.collider.gameObject.GetComponent<LogicObjeto>().Efecto();
                    Destroy(hitinfo.collider.gameObject);
                }
            }
        }
        
    }


    private void OnTriggerStay(Collider other)
    {
        Debug.Log(other.tag);


        if (other.tag == "Objeto" && other.GetComponent<LogicObjeto>().destruirAutomatico == true) 
        {
            other.GetComponent<LogicObjeto>().Efecto();
            Destroy(other.gameObject);
        }

        if(other.tag == "Objeto") 
        {
            if (Input.GetMouseButtonDown(1) && other.GetComponent<LogicObjeto>().destroyObject == false)
            {
                other.GetComponent<LogicObjeto>().Efecto();
                Destroy(other.gameObject);
            }
        }
    }
}
