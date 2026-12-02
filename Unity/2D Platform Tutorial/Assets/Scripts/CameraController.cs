using UnityEngine;

/// <summary>
/// Camera 2D figlia del player: il parenting la fa già seguire il player,
/// questo script regola in lerp solo l'offset (camera - player) così che
/// la vista resti sempre dentro l'area definita da un Collider2D.
/// Mettilo sulla Camera (ortografica) figlia del player.
/// </summary>
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public class CameraController : MonoBehaviour
{
    [Header("Area consentita")]
    [Tooltip("Collider 2D che delimita l'area in cui la camera può muoversi (consigliato: Is Trigger, su un layer che non collide col player).")]
    [SerializeField] private Collider2D bounds;

    [Header("Offset")]
    [Tooltip("Se attivo, l'offset di base viene preso dalla posizione della camera rispetto al player all'avvio.")]
    [SerializeField] private bool useStartOffset = true;
    [Tooltip("Offset di base (world space) rispetto al player, usato se 'Use Start Offset' è disattivo.")]
    [SerializeField] private Vector2 baseOffset = Vector2.zero;

    [Header("Smoothing")]
    [Tooltip("Velocità del lerp dell'offset. Più alto = più reattivo.")]
    [SerializeField, Min(0f)] private float smoothSpeed = 8f;
    [Tooltip("Se attivo, la camera non esce mai dall'area, nemmeno durante il lerp (niente vuoto visibile se il player corre verso il bordo).")]
    [SerializeField] private bool hardClamp = true;

    private Camera cam;
    private Transform player;
    private Vector2 currentOffset;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        player = transform.parent;

        if (player == null)
        {
            Debug.LogWarning($"{nameof(CameraController)}: la camera deve essere figlia del player.", this);
            enabled = false;
            return;
        }

        if (!cam.orthographic)
            Debug.LogWarning($"{nameof(CameraController)}: il calcolo dei bordi presuppone una camera ortografica.", this);

        if (useStartOffset)
            baseOffset = transform.position - player.position;
    }

    private void Start()
    {
        Snap();
    }

    private void LateUpdate()
    {
        Vector2 desired = GetDesiredOffset();

        // Lerp indipendente dal frame rate
        float t = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        currentOffset = Vector2.Lerp(currentOffset, desired, t);

        ApplyOffset();
    }

    /// <summary>Porta subito la camera nella posizione corretta, senza lerp (utile dopo teleport o respawn).</summary>
    public void Snap()
    {
        if (player == null) return;
        currentOffset = GetDesiredOffset();
        ApplyOffset();
    }

    /// <summary>Cambia l'area consentita (es. passaggio a un'altra stanza). Con snap = false la camera ci arriva in lerp.</summary>
    public void SetBounds(Collider2D newBounds, bool snap = false)
    {
        bounds = newBounds;
        if (snap) Snap();
    }

    private Vector2 GetDesiredOffset()
    {
        Vector2 playerPos = player.position;
        Vector2 clampedTarget = ClampToBounds(playerPos + baseOffset);
        return clampedTarget - playerPos;
    }

    private void ApplyOffset()
    {
        // Lavoro in world space: così flip del player con scale.x negativa non specchiano l'offset
        Vector2 pos = (Vector2)player.position + currentOffset;
        if (hardClamp) pos = ClampToBounds(pos);
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);
    }

    private Vector2 ClampToBounds(Vector2 p)
    {
        if (bounds == null || !bounds.enabled) return p;

        Bounds b = bounds.bounds;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        p.x = ClampAxis(p.x, b.min.x + halfW, b.max.x - halfW, b.center.x);
        p.y = ClampAxis(p.y, b.min.y + halfH, b.max.y - halfH, b.center.y);
        return p;
    }

    // Se l'area è più piccola della vista su un asse, la camera si centra su quell'asse
    private static float ClampAxis(float value, float min, float max, float center)
    {
        return min > max ? center : Mathf.Clamp(value, min, max);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (bounds != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(bounds.bounds.center, bounds.bounds.size);
        }

        Camera c = cam != null ? cam : GetComponent<Camera>();
        if (c != null && c.orthographic)
        {
            Gizmos.color = Color.cyan;
            float h = c.orthographicSize * 2f;
            Gizmos.DrawWireCube(transform.position, new Vector3(h * c.aspect, h, 0f));
        }
    }
#endif
}