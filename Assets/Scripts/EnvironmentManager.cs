using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    //encontrar en la escena todos los objetos tageados como "Pared"
    // y agregarlos a un array llamado "paredes"
    //al iniciar la escena deben desactivarse todos los elementos del array

    //crear array de tipo de tipo Pared todo los elementos de la escena 
    //que tengan ese script
    
    //Asignar a la propiedad del script que definirieron 
    //un valor aleatorio(Random.Range) entre un minimo y un maximo que eligo yo

    //agregar elemntos a los arrays debe hacerse antes de desactivarlos 

    // Start is called before the first frame update
    public GameObject[] paredes;
    public Pared[] ladrillosParedes;

    public int minValor = 30;
    public int maxValor = 60;

    void Start()
    {
        ladrillosParedes = FindObjectsOfType<Pared>();
        paredes = GameObject.FindGameObjectsWithTag("Pared");

        setarValor();
        DeactivateParedes();
    }

    void setarValor()
    {
        for (int i = 0; i < ladrillosParedes.Length; i++)
        {
            ladrillosParedes[i].ladrillos = Random.Range(minValor, maxValor);
        }
    }

    void DeactivateParedes()
    {
        for (int i = 0; i < paredes.Length; i++)
        {
            paredes[i].SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
