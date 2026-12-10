using UnityEngine;
using DG.Tweening;

public class ObstacleMover : MonoBehaviour
{
    [SerializeField]
    Vector3 MoveOffset = new Vector3(0, 3, 0);

    [SerializeField]
    float Duration = 1.5f;

    [SerializeField]
    float StartDelay = 0f;

    [SerializeField]
    Ease MoveEase = Ease.InOutSine;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

            rb.DOMove(rb.position + MoveOffset, Duration)
                .SetDelay(StartDelay)
                .SetEase(MoveEase)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(UpdateType.Fixed)
                .SetLink(gameObject);

    }
}
