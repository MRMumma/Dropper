using UnityEngine;

public class GameStart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //the first time the game is loaded to the main menu check if the application is running on mobile
        //and if not change the controls to keyboard controls
        if (Application.isMobilePlatform == false && GlobalVariables.firstLoad == true)
        {
            GlobalVariables.controls = 3;
            GlobalVariables.firstLoad = false;
        }
        else if (GlobalVariables.firstLoad == true)
        {
            GlobalVariables.firstLoad = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
