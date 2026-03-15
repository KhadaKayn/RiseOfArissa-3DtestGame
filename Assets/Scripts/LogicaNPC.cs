using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LogicaNPC : MonoBehaviour
{
    public GameObject SimboloMision;
    public Arissamove arissamove;
    public GameObject panelNPC;
    public GameObject panelInteraccion;
    public GameObject mision;
    public TextMeshProUGUI textomision;
    public bool jugadorCerca;
    public bool aceptarMision;
    public GameObject[] objetivos;
    public int numDeObjetivos;
    public GameObject botonDeMision;
    
    void Start()
{
    numDeObjetivos = objetivos.Length;

    if (textomision != null)
    {
        textomision.text = "Monedas de cazador" +
        "\n Restantes : " + numDeObjetivos;
    }

    arissamove = GameObject.FindGameObjectWithTag("Player").GetComponent<Arissamove>();

    if (SimboloMision != null)
        SimboloMision.SetActive(true);

    if (panelNPC != null)
        panelNPC.SetActive(false);
}

    
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E) && aceptarMision == false && arissamove.puedoSaltar == true) 
        {
            Vector3 posicionArissa = new Vector3(transform.position.x,arissamove.gameObject.transform.position.y,transform.position.z);
            arissamove.gameObject.transform.LookAt(posicionArissa);

            arissamove.animator.SetFloat("Velx", 0);
            arissamove.animator.SetFloat("VelY", 0);
            arissamove.enabled = false;
            panelNPC.SetActive(false);
            panelInteraccion.SetActive(true);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") 
        {
            jugadorCerca = true;
            if(aceptarMision == false)
            {
                panelNPC.SetActive(true);
            }
        }
        
    }




    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            jugadorCerca = false;

            panelNPC.SetActive(false);
            panelInteraccion.SetActive(false);
        }
    }


    public void No()
    {
        arissamove.enabled = true;
        panelNPC.SetActive(false);
        panelInteraccion.SetActive(true);
    }

    public void Si()
    {
        arissamove.enabled = true;
        aceptarMision = true;
        for (int i = 0; i < objetivos.Length; i++)
        {
            objetivos[i].SetActive(true);
        }
        jugadorCerca = false;
        SimboloMision.SetActive(false);
        panelNPC.SetActive(false);
        panelInteraccion.SetActive(false);
        mision.SetActive(true);





    }






}
