using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicPies : MonoBehaviour
{
    public LogicPies logicPies;
    public Arissamove arissamove;
    
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        arissamove.puedoSaltar = true;
    }

    private void OnTriggerExit(Collider other)
    {
        arissamove.puedoSaltar = false;
    }
}
