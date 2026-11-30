using UnityEngine;
using UnityEngine.SceneManagement;
public class ChangeLevel : MonoBehaviour
{
    [SerializeField] private string level = "SampleScene";
    public void LoadLevel()
    {
        SceneManager.LoadScene(level);
    }
}
