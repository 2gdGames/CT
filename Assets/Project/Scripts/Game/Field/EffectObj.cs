using DG.Tweening;
using UnityEngine;

public class EffectObj : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Sprite[] sprites;

    public void SetItem(bool ring, Color color, float size)
    {
        spriteRenderer.sprite = sprites[ring ? 1 : 0];
        spriteRenderer.color = color;

        float scale = size / spriteRenderer.sprite.rect.width;
        float duration = ring ? 0.4f : 0.25f;

        transform.localScale = Vector3.one * scale * 0.3f;

        transform.DOScale(scale, duration).SetEase(Ease.OutQuad).SetLink(gameObject);
        spriteRenderer.DOFade(0f, duration).SetEase(Ease.InQuad).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
    }
}
