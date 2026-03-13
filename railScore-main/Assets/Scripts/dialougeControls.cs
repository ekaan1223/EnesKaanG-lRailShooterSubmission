using UnityEngine;
using TMPro;

public class dialougeControls : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] string[] timeLineTextLines;

    [SerializeField] TMP_Text dialaougeText;

    int currentline = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextDialouge()
    {
        currentline++;
        dialaougeText.text = timeLineTextLines[currentline];
    }
}
