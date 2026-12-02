using UnityEngine;

public class ObjetoVida : MonoBehaviour
{
    public float healAmount = 25f;
    private void OnTriggerEnter(Collider other)
    {
        if (CompareTag("Player"))
        {
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.Curarse(healAmount);
                Destroy(gameObject);
            }
        }
    }
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
