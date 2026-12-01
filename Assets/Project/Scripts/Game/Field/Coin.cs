using DG.Tweening;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public void SetItem(Vector3 from, Vector3 to)
    {
        transform.position = from;

        if (from == to)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(gameObject);
        }
        else
        {
            transform.DOJump(to, 50f, 1, 0.45f).SetLink(gameObject);
        }
    }

    public void Collect()
    {
        transform.DOKill();

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);

        sequence.Append(transform.DOMove(transform.position + new Vector3(0f, 50f, 0f), 0.2f).SetEase(Ease.OutQuad));
        sequence.Join(transform.DOScale(1.4f, 0.2f));
        sequence.Append(transform.DOScale(0f, 0.1f));
        sequence.OnComplete(() => Destroy(gameObject));
    }
}
