using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayGame()
    {
        string selectedChar = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name;
        GameManager.instance.CharIndex = int.Parse(selectedChar);
        SceneManager.LoadScene("Gameplay");
    }
}
