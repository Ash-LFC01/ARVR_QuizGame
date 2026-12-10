using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class Player : MonoBehaviour
{
    float X, Z;

    [SerializeField]
    int Speed = 5;

    [SerializeField]
    float RotationSpeed = 10f;

    [SerializeField]
    TMP_Text CollisionText;
    Sequence textSequence;

    [SerializeField]
    TMP_Text CollisionCountText;
    int collisionCount = 0;

    [SerializeField]
    GameObject LevelCompleteButton;

    [SerializeField]
    string NextSceneName;

    bool levelFinished = false;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (CollisionText != null)
        {
            CollisionText.gameObject.SetActive(false);
        }

        UpdateCollisionCountUI();

        if (LevelCompleteButton != null)
        {
            LevelCompleteButton.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        X = Input.GetAxis("Horizontal");
        Z = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 direction = new Vector3(X, 0, Z);

        // Prevents moving faster diagonally
        if (direction.magnitude > 1f)
        {
            direction.Normalize();
        }

        // Move the cube
        rb.MovePosition(rb.position + Speed * Time.fixedDeltaTime * direction);

        // Rotate the front toward the movement direction
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Quaternion smoothRotation = Quaternion.Slerp(rb.rotation, targetRotation, RotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothRotation);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("BigBad"))
        {
            collisionCount++;
            UpdateCollisionCountUI();

        if (LevelCompleteButton != null)
        {
            LevelCompleteButton.SetActive(false);
        }

            if (CollisionText != null)
            {
                ShowCollisionText("Collided with object!", Color.darkRed);
            }
        }
    }

    void UpdateCollisionCountUI()
    {
        if (CollisionCountText != null)
        {
            CollisionCountText.text = "Times Collided: " + collisionCount;
        }
    }

    void ShowCollisionText(string message, Color textColor)
    {
        // Cancel any running animation so rapid hits restart the 3-second timer cleanly
        textSequence?.Kill();

        CollisionText.text = message;
        CollisionText.color = textColor;
        CollisionText.alpha = 0f;
        CollisionText.transform.localScale = Vector3.zero;
        CollisionText.gameObject.SetActive(true);

        textSequence = DOTween.Sequence()
            // Pop & fade in
            .Append(CollisionText.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack))
            .Join(DOTween.To(() => CollisionText.alpha, x => CollisionText.alpha = x, 1f, 0.3f))
            // Stay visible for 2 seconds
            .AppendInterval(2f)
            // Shrink & fade out
            .Append(CollisionText.transform.DOScale(0.8f, 0.25f).SetEase(Ease.InBack))
            .Join(DOTween.To(() => CollisionText.alpha, x => CollisionText.alpha = x, 0f, 0.25f))
            // Hide until the next collision
            .OnComplete(() => CollisionText.gameObject.SetActive(false))
            .SetLink(gameObject);
    }

    void OnTriggerEnter(Collider FinishTag)
    {
        if (FinishTag.CompareTag("Finish") && !levelFinished)
        {
            levelFinished = true;
            if (CollisionText != null)
            {
                ShowCollisionText("Level Complete!", Color.green);
            }
            if (LevelCompleteButton != null)
            {
                LevelCompleteButton.SetActive(true);
                LevelCompleteButton.transform.localScale = Vector3.zero;
                LevelCompleteButton.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetLink(LevelCompleteButton);
            }
        }
    }

    public void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(NextSceneName))
        {
            SceneManager.LoadScene(NextSceneName);
        }
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}