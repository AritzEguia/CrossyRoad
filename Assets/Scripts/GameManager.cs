using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;
    public SpawningManager spawningManager;


    public GameObject Player;
    
    Vector3 posicionInicio = new Vector3( 0f, 1, 6f);
    Quaternion rotacionInicial = Quaternion.identity;

    private GameObject jugadorInstanciado;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        jugadorInstanciado = Instantiate(Player, posicionInicio, rotacionInicial);
    }
    public void Morir(string NomEscena)
    {
        if (jugadorInstanciado != null)
        {
            Destroy(jugadorInstanciado);
            jugadorInstanciado = null;
        }

        SceneManager.LoadScene(NomEscena);
    }

}
