
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int scoreTotal = 0;
    public int scoreTotalRun = 0;
    public int scoreTotalNoCombo = 0;
    public float scoreMultiplier = 1f;
    public int totalPoints = 0;

    public TMP_Text ScoreHUD;
    public TMP_Text ScoreTotalHUD;
    public TMP_Text ScoreTotalScreen;
    public TMP_Text multiplier;
    public int displayScore;

    [SerializeField] private LevelManager levelManager;

    [Header("Score Popup")]
    [SerializeField] private ScorePopup scorePopupPrefab;
    [SerializeField] private RectTransform scorePopupSpawnPoint;
    [SerializeField] private RectTransform popupParent;

    private Coroutine scoreAnimation;

    void Start()
    {
        multiplier.text = "x1";
        ScoreRunText();
        ScoreTotalText();
    }

    public void AddScore(int targetPoints)
    {
        levelManager.TargetHit();

        // Remember the score before this hit
        int previousScore = scoreTotalRun;

        // Add the new raw points
        scoreTotalNoCombo += targetPoints;

        // Calculate the entire run score using the CURRENT multiplier
        scoreTotalRun = Mathf.RoundToInt(
            scoreTotalNoCombo * scoreMultiplier
        );

        // Calculate the difference for the popup
        int pointsEarned = scoreTotalRun - previousScore;

        ScorePopup popup = Instantiate(scorePopupPrefab, popupParent);
        popup.GetComponent<RectTransform>().position =
            scorePopupSpawnPoint.position;

        popup.Setup(pointsEarned);

        // Animate toward the new score
        if (scoreAnimation != null)
        {
            StopCoroutine(scoreAnimation);
        }

        displayScore = previousScore;
        scoreAnimation = StartCoroutine(AnimateScoreRoutine(scoreTotalRun));

        // Increase multiplier for the NEXT hit
        IncreaseMultiplier();

        ScoreTotalText();
    }

    public void IncreaseMultiplier()
    {
        scoreMultiplier = Mathf.Min(scoreMultiplier + 0.2f, 3f);

        multiplier.text = "x" + scoreMultiplier.ToString("0.0");
    }

    public void ResetMultiplier()
    {
        scoreMultiplier = 1f;
        multiplier.text = "x1";
    }

    private IEnumerator AnimateScoreRoutine(int finalScore)
    {
        float elapsed = 0f;
        float duration = 0.5f;
        float startPoints = displayScore;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            displayScore = (int)Mathf.Lerp(
                startPoints,
                finalScore,
                elapsed / duration
            );

            levelManager.UpdateStars(displayScore + scoreTotal);
            levelManager.SetPoints(displayScore + scoreTotal);
            ScoreRunText();

            yield return null;
        }

        displayScore = finalScore;
        ScoreRunText();

        scoreAnimation = null;
    }

    public void ScoreRunText()
    {
        ScoreHUD.text = displayScore.ToString();
    }

    public void ScoreTotalText()
    {
        totalPoints = scoreTotal + scoreTotalRun;

        ScoreTotalHUD.text = totalPoints.ToString();
        ScoreTotalScreen.text = totalPoints.ToString();
    }

    public void ScoreRunReset()
    {
        if (scoreAnimation != null)
        {
            StopCoroutine(scoreAnimation);
            scoreAnimation = null;
        }

        // Bank the multiplied run score
        scoreTotal += scoreTotalRun;

        // Clear current run
        scoreTotalRun = 0;
        scoreTotalNoCombo = 0;
        displayScore = 0;

        ResetMultiplier();

        ScoreRunText();
        ScoreTotalText();
    }
}
