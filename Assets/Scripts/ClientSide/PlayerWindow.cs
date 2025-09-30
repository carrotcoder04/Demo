using Michsky.MUIP;
using UnityEngine;

public class PlayerWindow : MonoBehaviour
{
    [SerializeField] private CustomInputField ping;
    [SerializeField] private SwitchManager interpolation;
    [SerializeField] private SwitchManager prediction;
    [SerializeField] private SwitchManager reconciliation;
    private CanvasGroup reconciliationCanvasGroup;
    private NetworkClientConfig config;
    public void Init(NetworkClientConfig config)
    {
        this.config = config;
        ping.inputText.onEndEdit.AddListener(OnPingChange);
        interpolation.onValueChanged.AddListener(OnInterpolationChange);
        prediction.onValueChanged.AddListener(OnPredictionChange);
        reconciliation.onValueChanged.AddListener(OnReconcilationChange);
        reconciliationCanvasGroup = reconciliation.GetComponent<CanvasGroup>();
        UpdateReconciliationState(reconciliation.isOn);
        SetPing(config.SimulatedPing);
    }
    public void SetPing(int value)
    {
        string text = value.ToString();
        if (value < 0)
        {
            value = 0;
        }
        ping.inputText.text = text;
        OnPingChange(text);
    }
    private void OnReconcilationChange(bool active)
    {
        config.EnableReconciliation = active;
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
        config.EnablePrediction = active;
    }

    private void OnInterpolationChange(bool active)
    {
        config.EnableInterpolation = active;
    }

    private void OnPingChange(string text)
    {
        if (int.TryParse(text, out int value))
        {
            if (value < 0)
            {
                ping.inputText.text = "0";
                value = 0;
            }
        }
        else
        {
            ping.inputText.text = "0";
            value = 0;
        }
        config.SimulatedPing = value;
    }
}
