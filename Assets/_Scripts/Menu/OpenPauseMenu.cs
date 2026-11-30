using UnityEngine;

public class OpenPauseMenu : MonoBehaviour
{
    [SerializeField] private Canvas pauseCanvas;

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            OpenPauseMenuCanvas();
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            OpenPauseMenuCanvas();
        }
    }

    public void OpenPauseMenuCanvas()
    {
        pauseCanvas.enabled = true;
        GameManager.Instance.ToggleGamePause(true);
    }
}
