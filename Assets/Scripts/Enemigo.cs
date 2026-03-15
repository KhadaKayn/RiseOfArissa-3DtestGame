using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    public int hp;
    public int danoArma;
    public int danoPuno;
    public int rutina;
    public float cronometro;
    public Animator animator;
    public Quaternion angulo;
    public float grado;

    public Collider colliderArma;
    public float tiempoEnfriamiento = 0.02f;
    private bool enfriamiento = false;

    public GameObject target;
    public bool atacando;
   
    void Start()
    {
        animator = GetComponent<Animator>();
        target = GameObject.Find("Arissa");
    }

    public void Comportamiento_Enemigo()
    {
       

        if (Vector3.Distance(transform.position,target.transform.position) > 5) 
        {
         animator.SetBool("Run", false);
         cronometro += 1 * Time.deltaTime;

         if(cronometro >= 4) 
         {
            rutina = Random.Range(0, 2);
            cronometro = 0;
         }

         switch(rutina) 
          {
            case 0:
                animator.SetBool("Walk", false);
                break;

            case 1:
                grado = Random.Range(0, 360);
                angulo = Quaternion.Euler(0, grado, 0);
                rutina++;
                break;

            case 2:
                transform.rotation = Quaternion.RotateTowards(transform.rotation, angulo, 0.5f);
                transform.Translate(Vector3.forward * 1 * Time.deltaTime);
                animator.SetBool("Walk", true);
                break;
         }

        }
        else 
        {
            if(Vector3.Distance(transform.position,target.transform.position) > 1) 
            { 
            var lookPos = target.transform.position - transform.position;
            lookPos.y = 0;
            var rotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, 3);
            animator.SetBool("Walk", false);

            animator.SetBool("Run", true);
            transform.Translate(Vector3.forward * 2 * Time.deltaTime);

                animator.SetBool("attack", false);
            }

            else
            {
                animator.SetBool("Walk", false);
                animator.SetBool("Run", false);

                animator.SetBool("attack", true);
                atacando = true;

                if(  !enfriamiento && target != null && Vector3.Distance(transform.position , target.transform.position) <= 1) 
                {
                    target.GetComponent<Arissamove>().RecibirDano(danoArma);
                    StartCoroutine(TiempoEnfriamiento());
                }
            }
        }
    }

    public void ActivarColliderArma()
    {
        colliderArma.enabled = true;
    }

    public void DesactivarColliderArma()
    {
        colliderArma.enabled = false;
    }

    private IEnumerator TiempoEnfriamiento()
    {
        enfriamiento = true;
        yield return new WaitForSeconds(tiempoEnfriamiento); 
        enfriamiento = false;
    }

    void Update()
    {
        Comportamiento_Enemigo();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!enfriamiento && (other.gameObject.tag == "armaImpacto" || other.gameObject.tag == "golpeImpacto" ))
        {
            if(animator != null)
            {
                animator.Play("RecibirDa�o");
            }

            hp -= danoArma;
            StartCoroutine(TiempoEnfriamiento());
        }

        if (other.gameObject.tag == "golpeImpacto")
        {
            if(animator != null)
            {
                animator.Play("RecibirDa�o");
            }
            hp -= danoPuno;
        }

        if(hp <=0)
        {
            Destroy(gameObject);
        }
    }
}
