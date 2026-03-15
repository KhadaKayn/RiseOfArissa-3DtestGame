using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogicHealthBarr : MonoBehaviour
{
    public int MaxHealth;
    public float ActualHealth;
    public Image imageBarrHealth;
    void Start()
    {
        ActualHealth = MaxHealth;
        
    }

    
    void Update()
    {
        RevisarVida();

        if (ActualHealth <= 0) 
        {
            gameObject.SetActive(false);
        }
        else if (ActualHealth > MaxHealth) 
        {
            ActualHealth = MaxHealth;
        }
        
    }

    public void RevisarVida() 
    {
        imageBarrHealth.fillAmount = ActualHealth/MaxHealth;
    }
}
