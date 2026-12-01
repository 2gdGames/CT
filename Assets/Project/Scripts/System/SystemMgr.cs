using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemMgr : Singleton<SystemMgr>
{
    const float BaseFixedDeltaTime = 0.02f;

    bool movable = true;
    string sceneNow = "Ready";

    public void SetSystem()
    {
        Application.targetFrameRate = 60;

        SceneManager.sceneLoaded += MoveEnd;
    }

    public void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = BaseFixedDeltaTime * Mathf.Max(scale, 0.001f);
    }

    public void MoveScene(string scene)
    {
        if (!movable)
        {
            return;
        }

        movable = false;
        sceneNow = scene;

        SetTimeScale(1f);

        SceneManager.LoadSceneAsync(scene);
    }

    void MoveEnd(Scene scene, LoadSceneMode mode)
    {
        movable = true;
    }

    public string GetSceneNow()
    {
        return sceneNow;
    }
}
