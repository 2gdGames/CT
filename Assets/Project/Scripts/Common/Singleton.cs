using UnityEngine;

public class Singleton<T> : MonoBehaviour
{
    static T _instance;

    public static T instance
    {
        get
        {
            return _instance;
        }
    }

    protected void Awake()
    {
        _instance = GetComponent<T>();
    }
}
