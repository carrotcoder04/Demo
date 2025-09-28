using Michsky.MUIP;
using UnityEngine;
using UnityEngine.UI;

public class PlayerWindow : MonoBehaviour
{
    [SerializeField] private CustomInputField lag;
    [SerializeField] private SwitchManager interpolation;
    [SerializeField] private SwitchManager prediction;
    [SerializeField] private SwitchManager reconciliation;
    [SerializeField] private SwitchManager showServerPosition;
    private CanvasGroup reconciliationCanvasGroup;

    private void Start()
    {
        lag.inputText.onEndEdit.AddListener(OnLagChange);
        interpolation.onValueChanged.AddListener(OnInterpolationChange);
        prediction.onValueChanged.AddListener(OnPredictionChange);
        reconciliation.onValueChanged.AddListener(OnReconcilationChange);
        showServerPosition.onValueChanged.AddListener(OnShowServerPositionChange);
        reconciliationCanvasGroup = reconciliation.GetComponent<CanvasGroup>();
        UpdateReconciliationState(reconciliation.isOn);
        SetLag(10);
    }

    public void SetLag(int value)
    {
        string text = value.ToString();
        if (value < 0)
        {
            value = 0;
        }
        lag.inputText.text = text;
        OnLagChange(text);
    }
    private void OnShowServerPositionChange(bool active)
    {
    }

    private void OnReconcilationChange(bool active)
    {

    }
    private void UpdateReconciliationState(bool predictionState)
    {
        if (!predictionState)
        {
            reconciliationCanvasGroup.alpha = 0.25f;
            reconciliationCanvasGroup.interactable = false;
            return;
        }
        reconciliationCanvasGroup.alpha = 1;
        reconciliationCanvasGroup.interactable = true;
    }
    private void OnPredictionChange(bool active)
    {
        UpdateReconciliationState(active);
    }

    private void OnInterpolationChange(bool active)
    {
    }

    private void OnLagChange(string text)
    {
        if (int.TryParse(text, out int value))
        {
            if (value < 0)
            {
                lag.inputText.text = "0";
            }
        }
        else
        {
            lag.inputText.text = "0";
        }
    }
}
