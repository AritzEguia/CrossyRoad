using UnityEngine;
using UnityEngine.SceneManagement;

public class Alma : MonoBehaviour
{
    public AudioSource audioSource;

    public string nomEscena;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            DontDestroyOnLoad(audioSource.gameObject);
            audioSource.Play();
            SceneManager.LoadScene(nomEscena);
        }
    }
}
