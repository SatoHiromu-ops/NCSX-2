
using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionButton : MonoBehaviour
{
    public void OpenOptions()
    {
        SceneManager.LoadScene("OptionsScene");
    }
}
