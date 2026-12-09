using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Game : MonoBehaviour
{
    [SerializeField] private Slider slider1;
    [SerializeField] private Slider roundSlider1;
    [SerializeField] private Slider roundSlider2;
    [SerializeField] private GameObject pivot1;
    [SerializeField] private GameObject pivot2;
    [SerializeField] private Button difficultyButton;
    [SerializeField] private Button checkWinButton;
    [SerializeField] private GameObject difficultyButtonText;
    [SerializeField] private GameObject winZone;
    [SerializeField] private GameObject winScreen;

    private enum Difficulty
    {
        Park,
        Easy,
        Medium,
        Hard
    }

    private TMP_Text difficultyText;

    private float basePivot1Angle;
    private float basePivot2Angle;
    private float progressIncreaseRate;
    private float progressDecreaseRate;
    private float targetShiftRange;
    private float targetShiftInterval = 2f;
    private const float targetAreaWidth = 18f;
    private Difficulty currentDifficulty = Difficulty.Easy;

    private void Start()
    {
        winScreen.SetActive(false);

        difficultyText = difficultyButtonText.GetComponent<TMP_Text>();

        TriggerShiftsTrueRandom();
        UpdateWinZone();

        basePivot1Angle = Mathf.DeltaAngle(0f, pivot1.transform.localEulerAngles.z);
        basePivot2Angle = Mathf.DeltaAngle(0f, pivot2.transform.localEulerAngles.z);

        ApplyDifficulty();
        UpdateDifficultyText();
        StartCoroutine(ShiftTargetAreasRoutine());
    }

    private void Update()
    {
        if (winScreen.activeSelf) return;

        UpdateProgressBar();

        if (slider1.value >= 0.999f)
        {
            slider1.value = 0;
        }
    }

    // Dials
    public void SetDial1Position(float position)
    {
        if (winScreen.activeSelf) return;

        roundSlider1.value = position;
    }

    public void SetDial2Position(float position)
    {
        if (winScreen.activeSelf) return;

        roundSlider2.value = position;
    }

    public float GetDial2Position()
    {
        return roundSlider2.value;
    }

    // Boosting
    public void Boost(float boost)
    {
        if (winScreen.activeSelf) return;

        if (IsRounderSlider2Target())
        {
            slider1.value += boost;
        }
        else
        {
            slider1.value -= boost;
        }

        TriggerShifts();
    }

    // Slider Target Detection
    private bool IsRounderSlider1Target()
    {
        return IsWithinTargetArea(roundSlider1, pivot1);
    }

    private bool IsRounderSlider2Target()
    {
        return IsWithinTargetArea(roundSlider2, pivot2);
    }

    private bool IsWithinTargetArea(Slider roundSlider, GameObject pivot)
    {
        float targetAngle = -pivot.transform.localEulerAngles.z;
        float difference = Mathf.DeltaAngle(targetAngle, roundSlider.value);

        return Mathf.Abs(difference) <= targetAreaWidth * 0.5f;
    }

    private void SetTargetArea(GameObject pivot, float baseAngle)
    {
        float shiftedAngle = baseAngle + Random.Range(-targetShiftRange, targetShiftRange);

        pivot.transform.localRotation = Quaternion.Euler(0f, 0f, shiftedAngle);
    }

    private void TriggerShiftsTrueRandom()
    {
        pivot1.transform.localEulerAngles = new Vector3(
            pivot1.transform.localEulerAngles.x,
            pivot1.transform.localEulerAngles.y,
            Random.Range(0f, 360f)
        );

        pivot2.transform.localEulerAngles = new Vector3(
            pivot2.transform.localEulerAngles.x,
            pivot2.transform.localEulerAngles.y,
            Random.Range(0f, 360f)
        );
    }

    private void TriggerShifts()
    {
        SetTargetArea(pivot1, basePivot1Angle);
        SetTargetArea(pivot2, basePivot2Angle);
        UpdateWinZone();
    }

    private IEnumerator ShiftTargetAreasRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(targetShiftInterval);

            if (winScreen.activeSelf) continue;

            TriggerShifts();

            Debug.Log("Shift! " + targetShiftInterval + "s");
        }
    }

    // WinZone
    private void UpdateWinZone()
    {
        Vector3 pos = winZone.transform.localPosition;

        pos.x = Random.Range(-70f, 70f);

        winZone.transform.localPosition = pos;
    }

    public bool IsWithinWinZone()
    {
        float sliderX = Mathf.Lerp(-70f, 70f, slider1.value);
        float difference = Mathf.Abs(sliderX - winZone.transform.localPosition.x);

        return difference <= targetAreaWidth * 0.5f;
    }

    // Winning Screen
    public void WinCheck()
    {
        if (winScreen.activeSelf) return;

        if (IsWithinWinZone())
        {
            Debug.Log("WINNER");
            winScreen.SetActive(true);
        }
    }

    public void CloseWinScreen()
    {
        winScreen.SetActive(false);
    }

    // Progress Bar
    private void UpdateProgressBar()
    {
        if (slider1 == null)
        {
            return;
        }

        bool bothSlidersInTarget = IsRounderSlider1Target() &&
                                   IsRounderSlider2Target();

        float rate = bothSlidersInTarget ? progressIncreaseRate : -progressDecreaseRate;

        slider1.value = Mathf.Clamp(
            slider1.value + rate * Time.deltaTime,
            slider1.minValue,
            slider1.maxValue
        );
    }

    // Difficulty
    public void ChangeDifficulty()
    {
        if (winScreen.activeSelf) return;

        currentDifficulty = (Difficulty)(((int)currentDifficulty + 1) % 4);

        ApplyDifficulty();
        UpdateDifficultyText();

        Debug.Log("Difficulty set to " + currentDifficulty);
    }

    private void UpdateDifficultyText()
    {
        if (difficultyText != null)
        {
            difficultyText.text = currentDifficulty.ToString();
        }
    }

    private void ApplyDifficulty()
    {
        switch (currentDifficulty)
        {
            case Difficulty.Park:
                progressIncreaseRate = 0.5f;
                progressDecreaseRate = 0.01f;
                targetShiftRange = 18f;
                targetShiftInterval = 15f;
                break;

            case Difficulty.Easy:
                progressIncreaseRate = 0.12f;
                progressDecreaseRate = 0.05f;
                targetShiftRange = 18f;
                targetShiftInterval = 6.5f;
                break;

            case Difficulty.Medium:
                progressIncreaseRate = 0.05f;
                progressDecreaseRate = 0.08f;
                targetShiftRange = 36f;
                targetShiftInterval = 5f;
                break;

            case Difficulty.Hard:
                progressIncreaseRate = 0.12f;
                progressDecreaseRate = 0.11f;
                targetShiftRange = 90f;
                targetShiftInterval = 2.5f;
                break;
        }
    }

    public void Reset()
    {
        winScreen.SetActive(false);

        slider1.value = 0f;
        roundSlider1.value = 180f;
        roundSlider2.value = 180f;

        TriggerShiftsTrueRandom();
        UpdateWinZone();
    }
}