using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Suelo : MonoBehaviour
{

    public GameObject obstaculo;
    public GameObject VidaObjeto;
    private List<GameObject> objetosGenerados = new List<GameObject>();
    public Transform t1;
    public Transform t2;
    public Transform t3;
    public Transform t4;
    public Transform t5;
    public static int contador = 0;
    void Start()
    {
        SpawnObstaculo();
    }

    void Update()
    {

    }

    private void SpawnObstaculo()
    {
        if(contador < 5){
            contador++;
            return;
        }
        else{
            int posObstaculo = Random.Range(1, 6);
            int posObjetoVida = posObstaculo;
            while (posObjetoVida == posObstaculo)
            {
                posObjetoVida = Random.Range(1, 6);
            }
            if (posObstaculo == 1)
            {
                GameObject nuevoObstaculo = Instantiate(obstaculo, new Vector3(t1.transform.position.x, 0.5f, t1.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevoObstaculo);
            }
            else if (posObstaculo == 2)
            {
                GameObject nuevoObstaculo = Instantiate(obstaculo, new Vector3(t2.transform.position.x, 0.5f, t2.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevoObstaculo);
            }
            else if (posObstaculo == 3)
            {
                GameObject nuevoObstaculo = Instantiate(obstaculo, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevoObstaculo);
            }
            else if (posObstaculo == 4)
            {
                GameObject nuevoObstaculo = Instantiate(obstaculo, new Vector3(t4.transform.position.x, 0.5f, t4.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevoObstaculo);
            }
            else if (posObstaculo == 5)
            {
                GameObject nuevoObstaculo = Instantiate(obstaculo, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevoObstaculo);
            }
            if (posObjetoVida == 1)
            {
                GameObject nuevaVida = Instantiate(VidaObjeto, new Vector3(t1.transform.position.x, 0.5f, t1.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevaVida);
            }
            else if (posObjetoVida == 2)
            {
                GameObject nuevaVida = Instantiate(VidaObjeto, new Vector3(t2.transform.position.x, 0.5f, t2.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevaVida);
            }
            else if (posObjetoVida == 3)
            {
                GameObject nuevaVida = Instantiate(VidaObjeto, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevaVida);
            }
            else if (posObjetoVida == 4)
            {
                GameObject nuevaVida = Instantiate(VidaObjeto, new Vector3(t4.transform.position.x, 0.5f, t4.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevaVida);
            }
            else if (posObjetoVida == 5)
            {
                GameObject nuevaVida = Instantiate(VidaObjeto, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
                objetosGenerados.Add(nuevaVida);
            }
        }
    }
    private void OnDisable()
    {
        foreach (GameObject objeto in objetosGenerados)
        {
            if (objeto != null)
            {
                Destroy(objeto);
            }
        }

        objetosGenerados.Clear();
    }
}