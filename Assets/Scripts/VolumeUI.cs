using UnityEngine;
using UnityEngine.UI; // Obrigatório para lidar com Sliders

public class VolumeUI : MonoBehaviour
{
    public Slider sliderDeVolume;

    void Start()
    {
        if (sliderDeVolume != null && AudioManager.Instance != null)
        {
            // Ajusta a barrinha visualmente para bater com o volume salvo
            sliderDeVolume.value = AudioManager.Instance.GetVolume();

            // Avisa o AudioManager toda vez que o jogador arrastar a bolinha
            sliderDeVolume.onValueChanged.AddListener(AtualizarVolume);
        }
    }

    public void AtualizarVolume(float valor)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(valor);
        }
    }
}