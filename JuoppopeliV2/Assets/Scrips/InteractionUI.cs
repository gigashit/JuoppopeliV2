using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private GameObject interactionPopup;

    private void Start()
    {
        Hide();
    }

    public void Show(string text)
    {
        TMP_Text uiText = interactionPopup.GetComponentInChildren<TMP_Text>();

        if (uiText != null)
        {
            uiText.text = text;
        }
        else
        {
            Debug.LogWarning("UI Text in InteractionPopUp not found");
        }

            interactionPopup.SetActive(true);
    }

    public void Hide()
    {
        interactionPopup.SetActive(false);
    }
}
