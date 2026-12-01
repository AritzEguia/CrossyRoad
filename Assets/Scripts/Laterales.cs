using UnityEngine;

public class Laterales : MonoBehaviour
{
    public GameObject playerPosition;
    public GameObject m1;
    public GameObject m2;
    public GameObject fondo;
    public float velocity;
    public float distancia = 6.5f;

    bool listo = false;
    bool muerto = false;

    void LateUpdate()
    {
        if (!listo)
        {
            playerPosition = GameObject.FindWithTag("Player");

            if (playerPosition == null) return;

            Vector3 posPlayer = playerPosition.transform.position;

            m1.transform.position = posPlayer + Vector3.left * distancia;
            m2.transform.position = posPlayer + Vector3.right * distancia;
            fondo.transform.position = posPlayer + Vector3.down;

            Detector d1 = m1.AddComponent<Detector>();
            d1.padre = this;
            Detector d2 = m2.AddComponent<Detector>();
            d2.padre = this;

            listo = true;
        }

        transform.Translate(Vector3.forward * velocity * Time.deltaTime, Space.World);
    }

    public void OnTriggerEnter(Collider collision)
    {
        Matar(collision.gameObject);
    }

    public void Matar(GameObject obj)
    {
        if (muerto || !obj.CompareTag("Player")) return;

        muerto = true;
        Destroy(obj);
        GameManager.Instance.Morir("Muerte");
    }

    public class Detector : MonoBehaviour
    {
        public Laterales padre;

        void OnTriggerEnter(Collider other)
        {
            padre.Matar(other.gameObject);
        }

        void OnCollisionEnter(Collision collision)
        {
            padre.Matar(collision.gameObject);
        }
    }
}