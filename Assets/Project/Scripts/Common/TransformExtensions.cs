using UnityEngine;

public static class TransformExtensions
{
    public static void DestroyChildren(this Transform transform)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(transform.GetChild(i).gameObject);
            }
            else
            {
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }
}
