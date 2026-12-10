using UnityEngine;
using DG.Tweening;

public class ObstacleSpinner : MonoBehaviour
{
    [SerializeField]
    Vector3 SpinAxis = new Vector3(0, 360, 0);

    [SerializeField]
    float Duration = 2f;

    [SerializeField]
    Ease SpinEase = Ease.Linear;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

            rb.DORotate(SpinAxis, Duration, RotateMode.FastBeyond360)
                .SetRelative()
                .SetEase(SpinEase)
                .SetLoops(-1, LoopType.Incremental)
                .SetUpdate(UpdateType.Fixed)
                .SetLink(gameObject);
    }
}
