using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeWeapon : MonoBehaviour
{
    public GameObject[] armas;
    public BoxCollider[] armasBoxcol;
    public BoxCollider punoBoxCol;
    public Arissamove arissamove;
    void Start()
    {
        DesactivarCollidersArmas();
        
    }

   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) 
        {
            DesactiveWeapon();
        }
        
    }


    public void Activeweapon(int numero) 
    {
        for(int i = 0; i < armas.Length; i++) 
        {
            armas[i].SetActive(false);
        }
        armas[numero].SetActive(true);

        arissamove.weaponA = true;
    }


    public void DesactiveWeapon() 
    {
        for (int i = 0; i < armas.Length; i++) 
        {
            armas[i].SetActive(false);
        }
        arissamove.weaponA = false;
    }

    public void ActivarCollidersArmas()
{
    if (arissamove.weaponA)
    {
        for (int i = 0; i < armasBoxcol.Length; i++)
        {
            if (armasBoxcol[i] != null)
            {
                armasBoxcol[i].enabled = true;
            }
        }
    }
    else
    {
        if (punoBoxCol != null)
        {
            punoBoxCol.enabled = true;
        }
    }
}

    public void DesactivarCollidersArmas() 
{
    for(int i = 0; i < armasBoxcol.Length; i++)
    {
        if (armasBoxcol[i] != null)
        {
            armasBoxcol[i].enabled = false;
        }
    }

    if (punoBoxCol != null)
    {
        punoBoxCol.enabled = false;
    }
}
    
}
