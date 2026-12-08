using System.Xml.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{
    [Header("Configuracion de Vida")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float healthDecayRate = 5f;
    [Header("Interfaz")]
    public Slider BarraVida;

    void Start()
    {
        GameObject objBarra = GameObject.Find("Slider"); // Pon aquí el nombre exacto en la jerarquía
        if (objBarra != null)
        {
            BarraVida = objBarra.GetComponent<Slider>();
        }
        currentHealth = maxHealth;
        if (BarraVida != null)
        {
            BarraVida.maxValue = maxHealth;
            BarraVida.value = currentHealth;
        }
    }
    void Update()
    {
        RecibirDano(healthDecayRate * Time.deltaTime);
    }
    public void RecibirDano(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void Curarse(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (BarraVida != null)
        {
            BarraVida.value = currentHealth;
        }

    }
    void Die()
    {
        GameManager.Instance.Morir("Muerte");
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("ObjetoVida")){
            Curarse(15);
            Destroy(other.gameObject);
        }
    }
}
