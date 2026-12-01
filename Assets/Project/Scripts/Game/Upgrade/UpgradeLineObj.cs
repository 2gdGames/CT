using UnityEngine;
using UnityEngine.UI;

public class UpgradeLineObj : MonoBehaviour
{
    [SerializeField] Image img;

    public void SetItem(Vector2 from, Vector2 to, bool active)
    {
        RectTransform rect = (RectTransform)transform;
        Vector2 delta = to - from;

        rect.anchoredPosition = (from + to) * 0.5f;
        rect.sizeDelta = new Vector2(delta.magnitude, 10f);
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

        img.color = active ? new Color(1f, 0.85f, 0.35f) : new Color(0.35f, 0.32f, 0.4f);
    }
}
