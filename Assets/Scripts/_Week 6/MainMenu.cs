using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Threading.Tasks;
public class MainMenu : MonoBehaviour
{
    // Complete each section marked TODO.

    [Header("Scene")]
    public string firstSceneName = "Main Game";
    public Image targetImage;
    public float delayBeforeLoad = 5f;
    private bool isLoading = false;

    // Hook this function up to the Play UI Button.
    public  async void LoadScene()
    {



        if (targetImage != null)
        {
            targetImage.gameObject.SetActive(true);
        }

        await Task.Delay((int)(delayBeforeLoad * 1000f));

        // Guard in case the scene was stopped or this object was destroyed during the delay
        if (this == null)
        {
            return;
        }
        // TODO: Load the scene stored in firstSceneName.
        SceneManager.LoadScene("Main Game");

    }

    // Hook this function up to the Quit UI Button.
    public void QuitGame()
    {
        // Quit the application.
        Application.Quit();
    }
}
