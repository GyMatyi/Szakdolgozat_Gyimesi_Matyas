using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioSource[] sources;
    public Sound[] sounds;
    public Slider volumeSlider;
    private void Start()
    {
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i].clip = sounds[i].clip;
            sources[i].volume = sounds[i].volume;
            sources[i].loop = sounds[i].loop;

        }

        PlaySound("Theme");
        PlaySound("Game Start");


    }

    public void PlaySound(string name) {

        for (int i = 0; i < sources.Length; i++)
        {
            if (sounds[i].name == name)
            {
                sources[i].Play();

            }
        }
    }

    public void ChangeVolume() {
        AudioListener.volume = volumeSlider.value;
    }
}
