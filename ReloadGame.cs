using UnityEngine;
using UnityEngine.SceneManagement;
public class ReloadGame : MonoBehaviour
{

    // function StartGame are for the start button in the menu,
    // it will load the next scene which is the game scene
    public void ReloadCurrentScene()
    {
        SceneManager.LoadScene(0);
    }

}