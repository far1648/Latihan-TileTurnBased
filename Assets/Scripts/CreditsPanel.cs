using UnityEngine;

public class CreditsPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    
    void Start()
    {
        panel.SetActive(false);
    }

    public void Open()
    {
        panel.SetActive(true);
    }
    
    public void Close()
    {
        panel.SetActive(false);
    }
}