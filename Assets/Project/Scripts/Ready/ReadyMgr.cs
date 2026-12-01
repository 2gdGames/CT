using UnityEngine;

public class ReadyMgr : Singleton<ReadyMgr>
{
    [SerializeField] GameObject rootCanvas;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(rootCanvas);

        SystemMgr.instance.SetSystem();

        CSVMgr.instance.LoadCSV();

        SystemMgr.instance.MoveScene("Game");
    }
}
