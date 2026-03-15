using UnityEngine.SceneManagement;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arissamove : MonoBehaviour
{
    public LogicHealthBarr logicHealthBarr;

    public bool weaponA;
    public bool weaponAR;
    public float runspeed = 7;
    public float rotationSpeed = 250;
    public int velRun;
    public Animator animator;
    public bool estoyAgachado;

    private float x, y;

    public float tiempoEnfriamiento = 0.22f;
    private bool enfriamiento = false;

    public Rigidbody rb;
    public float JumpForce = 8f;
    public bool puedoSaltar;

    public float velocidadInicial;
    public float velocidadAgachado;

    public float DuracionAtaque = 1f;
    private bool Atacando;
    public bool puedeMoverse;

    void Start()
    {
        Atacando = false; 
        puedoSaltar = false;
        animator = GetComponent<Animator>();
        puedeMoverse = true;

        velocidadInicial = runspeed;
        velocidadAgachado = runspeed * 0.5f;

        logicHealthBarr = GetComponent<LogicHealthBarr>();
    }
    void FixedUpdate()
    {
        if (!Atacando) 
        {
            transform.Rotate(0, x * Time.deltaTime * rotationSpeed, 0);
            transform.Translate(0, 0, y * Time.deltaTime * runspeed);
        }
      
    }

     void Update()
     {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        if (Input.GetMouseButtonDown(0)  && !Atacando) 
        {
            if (!puedoSaltar)
            {
                PerformAttack();
            }
            PerformAttack();
        }
        
        if (!Atacando)
        {
            animator.SetFloat("Velx", x);
            animator.SetFloat("VelY",y);
        }
           

        if (puedoSaltar) 
        {
            if (!Atacando) 
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    animator.SetBool("Salto", true);
                    rb.AddForce(new Vector3(0, JumpForce, 0), ForceMode.Impulse);
                }

                if (Input.GetKey(KeyCode.LeftControl))
                {
                    animator.SetBool("agachado", true);
                    runspeed = velocidadAgachado;
                }
                else
                {
                    animator.SetBool("agachado", false);
                    runspeed = velocidadInicial;
                }
            }
            
            animator.SetBool("Tocar suelo", true);

        }
        else 
        {
         Estoycayendo();
        }
        

     }

    public void Estoycayendo() 
    {
        animator.SetBool("Tocar suelo", false);
        animator.SetBool("Salto", false);
    }

    void PerformAttack()
    {
        if (weaponA)
        {
            animator.SetTrigger("golpeSW");
        }
        else
        {
            animator.SetTrigger("golpe");
        }

        Atacando = true;
        StartCoroutine(EndAttack());
    }
    public void DejeDeatacar() 
    {
        Atacando = false;
      
    }


    void OnTriggerEnter(Collider coll)
    {
        if (coll.CompareTag("ArmaE"))
        {
            logicHealthBarr.ActualHealth -= 5;
        }
    }

    public void RecibirDano(float cantidad) 
    {
        if(logicHealthBarr != null) 
        {
            logicHealthBarr.ActualHealth -=cantidad;
        }


    }


    IEnumerator EndAttack()
    {
        yield return new WaitForSeconds(DuracionAtaque);

        animator.SetBool("golpeSW", false);
        animator.SetBool("golpe", false);
        Atacando = false;
    }

}