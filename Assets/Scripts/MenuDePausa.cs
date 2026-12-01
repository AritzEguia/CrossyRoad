using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuDePausa : MonoBehaviour
{
    public GameObject menuPausa;
    public bool juegoPausado = false;
    void Start()
    {
        Time.timeScale = 1f;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                reanudar();
            }
            else
            {
                pausar();
            }
        }
    }
    public void reanudar()
    {
        menuPausa.SetActive(false);
        Time.timeScale = 1f;
        juegoPausado = false;
    }
    public void pausar()
    {
        menuPausa.SetActive(true);
        Time.timeScale = 0f;
        juegoPausado = true;
    }
    public void volverAlMenu()
    {
        Time.timeScale = 1f;
        juegoPausado = false;
        SceneManager.LoadScene("Menu_principal");
    }
}
