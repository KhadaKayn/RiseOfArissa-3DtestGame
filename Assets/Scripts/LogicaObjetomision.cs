
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class LogicaObjomision: MonoBehaviour
{
    public LogicaNPC logicaNPC;

    void Start()
    {
     

    }


    void Update()
    {

    }

    private void OnTriggerEnter(Collider col)
    {
        if(col.tag == "Player")
        {
            logicaNPC.numDeObjetivos--;
            logicaNPC.textomision.text = "Monedas de cazador" +
            "\n Restantes : " + logicaNPC.numDeObjetivos;

            if(logicaNPC.numDeObjetivos <= 0)
            {
                logicaNPC.textomision.text = "Mision Cumplida";
                logicaNPC.botonDeMision.SetActive(true);
            }

            transform.parent.gameObject.SetActive(false);
        }
    }
}