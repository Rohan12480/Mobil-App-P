using UnityEngine;

public class topMenu : MonoBehaviour
{

    public GameObject videoPanel;
    public GameObject foodPanel;
    public GameObject mathPanel; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void changePanel(string nameofPanel) 
    {
        videoPanel.SetActive(nameofPanel == "video");
        foodPanel.SetActive(nameofPanel == "food");
        mathPanel.SetActive(nameofPanel == "math"); 
    }

}
