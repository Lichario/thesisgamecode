using UnityEngine;
using UnityEngine.UI;

public class EnterMenu : MonoBehaviour
{
    public GameObject menuCanvas;  // Reference to the menu canvas
    public Button continueButton;  // Reference to the continue button

    private bool isMenuActive = false;

    void Start()
    {
        if (menuCanvas != null)
        {
            menuCanvas.SetActive(false);  // Ensure menu is hidden at the start
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(CloseMenu);  // Add listener to the button
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    void ToggleMenu()
    {
        isMenuActive = !isMenuActive;  // Toggle the menu state
        menuCanvas.SetActive(isMenuActive);

        if (isMenuActive)
        {
            Time.timeScale = 0;  // Pause the game
        }
        else
        {
            Time.timeScale = 1;  // Resume the game
        }
    }

    public void CloseMenu()
    {
        Debug.Log("Continue button clicked");
        isMenuActive = false;
        menuCanvas.SetActive(false);  // Hide the menu
        Time.timeScale = 1;  // Resume the game
    }
}
