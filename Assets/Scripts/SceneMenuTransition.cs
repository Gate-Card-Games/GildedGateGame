using UnityEngine;

public class SceneMenuTransition : MonoBehaviour
{
    [SerializeField] bool needsDeck;
    public bool needsPlay = false;
    private void Awake()
    {
        needsPlay = false;
    }

    private GridStorage grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = GameObject.FindWithTag("Grid").GetComponent<GridStorage>();
    }
    public void ChangeScene(string sceneName)
    {
        if(sceneName == "OpenWorldTest" && grid == default)
            return;
        if (!needsDeck && !needsDeck)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
        if (LevelManager.Instance.deck.debugCard != null)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
     
     
       
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
