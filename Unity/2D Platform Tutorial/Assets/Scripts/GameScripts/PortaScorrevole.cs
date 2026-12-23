using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PortaScorrevole : MonoBehaviour
{
    [SerializeField] Sprite[] frames;          // frame 0-20
    [SerializeField] float durata = 1.2f;
    [SerializeField] Ease ease = Ease.InOutSine;
    [SerializeField] Collider2D colliderSolido; // quello che blocca il player

    SpriteRenderer sr;
    bool aperta;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = frames[0];
    }

    public void Apri()
    {
        if (aperta) return;
        aperta = true;

        int i = 0;
        DOTween.To(() => i, x =>
        {
            i = x;
            sr.sprite = frames[i];
        }, frames.Length - 1, durata)
            .SetEase(ease)
            .SetLink(gameObject)
            .OnComplete(() => colliderSolido.enabled = false);
    }
}
