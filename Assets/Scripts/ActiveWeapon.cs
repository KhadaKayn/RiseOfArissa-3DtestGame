using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    public TakeWeapon takeWeapon;
    public int numeroArma;
    void Start()
    {
        takeWeapon = GameObject.FindGameObjectWithTag("Player").GetComponent<TakeWeapon>();
    }


    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player") 
        {
            takeWeapon.Activeweapon(numeroArma);
            Destroy(gameObject);
        }
    }
}
