using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ButtonSound : MonoBehaviour
{
    public AudioSource buttonClickSound; 

    private void Start()
    {
        
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable button = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        if (button != null)
        {
            button.selectEntered.AddListener(PlayButtonSound);
        }
        else
        {
            Debug.LogError("❌ ButtonSound: No XRBaseInteractable found on " + gameObject.name);
        }
    }

    private void PlayButtonSound(SelectEnterEventArgs args)
    {
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }
        else
        {
            Debug.LogWarning("⚠️ ButtonSound: No AudioSource assigned on " + gameObject.name);
        }
    }
}

