using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicObjeto : MonoBehaviour
{
    public bool destroyObject;
    public bool destruirAutomatico;
    public Arissamove arissamove;
    public int tipo;
    void Start()
    {
        arissamove = GameObject.FindGameObjectWithTag("Player").GetComponent<Arissamove>();
    }

    void Update()
    {
        
    }

    public void Efecto() 
    {
        switch (tipo) 
        {
            case 1:

                arissamove.velRun += 3;
                break;

            case 2:
                arissamove.JumpForce += 2; 
                break;


            default:
                Debug.Log("Sin efecto");
                break;
        }
    }
}
