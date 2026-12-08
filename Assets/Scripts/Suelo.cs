using UnityEngine;

public class Suelo : MonoBehaviour
{

    public GameObject obstaculo;
    public GameObject VidaObjeto;
    public Transform t1;
    public Transform t2;
    public Transform t3;
    public Transform t4;
    public Transform t5;

    void Start()
    {
        SpawnObstaculo();
    }

    void Update()
    {

    }

    private void SpawnObstaculo()
    {
        int posObstaculo = Random.Range(1, 7);
        int posObjetoVida = posObstaculo;
        while (posObstaculo == posObjetoVida)
        {
            posObjetoVida = Random.Range(1, 6);
        }
        if (posObstaculo == 1)
        {
            Instantiate(obstaculo, new Vector3(t1.transform.position.x, 0.5f, t1.transform.position.z), Quaternion.identity);
        }
        else if (posObstaculo == 2)
        {
            Instantiate(obstaculo, new Vector3(t2.transform.position.x, 0.5f, t2.transform.position.z), Quaternion.identity);
        }
        else if (posObstaculo == 3)
        {
            Instantiate(obstaculo, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
        }
        else if (posObstaculo == 4)
        {
            Instantiate(obstaculo, new Vector3(t4.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
        else if (posObstaculo == 5)
        {
            Instantiate(obstaculo, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
        if (posObjetoVida == 1)
        {
            Instantiate(VidaObjeto, new Vector3(t1.transform.position.x, 0.5f, t1.transform.position.z), Quaternion.identity);
        }
        else if (posObjetoVida == 2)
        {
            Instantiate(VidaObjeto, new Vector3(t2.transform.position.x, 0.5f, t2.transform.position.z), Quaternion.identity);
        }
        else if (posObjetoVida == 3)
        {
            Instantiate(VidaObjeto, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
        }
        else if (posObjetoVida == 4)
        {
            Instantiate(VidaObjeto, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
        else if (posObjetoVida == 5)
        {
            Instantiate(VidaObjeto, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
    }
}