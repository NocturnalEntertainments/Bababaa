using UnityEngine;
using DG.Tweening;

public class BulletController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        PopBullet();
    }

    public void PopBullet(float scaleUp = 1.4f, float duration = 0.12f)
    {
        transform.DOKill(true);
        spriteRenderer.DOKill(true);

        Vector3 originalScale = transform.localScale;

        transform.rotation = Quaternion.identity;

        Sequence fireSeq = DOTween.Sequence();

        fireSeq.Join(transform.DOScale(new Vector3(originalScale.x * scaleUp, originalScale.y * (scaleUp * 0.6f), originalScale.z), duration)
            .SetEase(Ease.OutBack));

        fireSeq.Join(transform.DORotate(new Vector3(0, 0, Random.Range(-35f, 35f)), duration)
            .SetEase(Ease.OutQuad));

        fireSeq.Join(transform.DOScale(originalScale, duration * 0.7f).SetEase(Ease.InBack));

        fireSeq.Play();
    }

    public void FlipImageY()
    {
        spriteRenderer.flipY = true;
    }

    private void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        VFXManager.Instance.PlayVFX("Fireball_Explode_VFX", transform.position, transform.rotation);
    }

}
