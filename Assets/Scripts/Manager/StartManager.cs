using UnityEngine;

public class StartManager : MonoBehaviour
{
    private SceneMenuTransition sceneM;
    private void Awake()
    {
        sceneM = GetComponent<SceneMenuTransition>();
    }
    public void SetTrue()
    {
        sceneM.needsPlay = true;
    }
    public void SetFalse()
    {
        sceneM.needsPlay = false;
    }
}
