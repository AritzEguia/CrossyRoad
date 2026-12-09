using UnityEngine;
using UnityEngine.UI;

public class VolumenSimple : MonoBehaviour
{
    [SerializeField] private Slider sliderVolumen;

    private void Start()
    {
        // Recupera el volumen guardado (si es la primera vez, será 1)
        float volumenGuardado = PlayerPrefs.GetFloat("VolumenGeneral", 1f);
        sliderVolumen.value = volumenGuardado;
        AudioListener.volume = volumenGuardado;
    }

    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat("VolumenGeneral", valor);
    }
}