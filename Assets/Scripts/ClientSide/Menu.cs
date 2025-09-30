using DG.Tweening;
using Michsky.MUIP;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static Michsky.MUIP.WindowManager;
using WindowManager = Michsky.MUIP.WindowManager;

public class Menu : MonoBehaviour
{
    [SerializeField] private SliderManager fovSlider;
    [SerializeField] private ButtonManager closeBtn;
    [SerializeField] private WindowManager windowManager;
    [SerializeField] private ButtonManager menuBtn;
    [SerializeField] private Transform menuTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration;
    [SerializeField] private GameController game;
    [SerializeField] private SliderManager tickSlider;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Transform windowContainer;
    [SerializeField] private ButtonManager playerBtnPrefab;
    [SerializeField] private PlayerWindow playerWindowPrefab;
    private NetworkServerConfig serverConfig;

    private Vector2 lastPosition;
    private Vector2 originalScale;
    private bool isTweening;
    public static Menu Instance { get; private set; }
    public void Init(float fov, NetworkServerConfig config)
    {
        Instance = this;
        this.serverConfig = config;
        fovSlider.mainSlider.onValueChanged.AddListener(UpdateCamera);
        tickSlider.mainSlider.onValueChanged.AddListener(UpdateServerTickPerSecond);
        closeBtn.onClick.AddListener(CloseMenu);
        menuBtn.onClick.AddListener(OpenMenu);
        originalScale = menuTransform.localScale;
        SetInitState(fov);
    }
    private void SetInitState(float fov)
    {
        fovSlider.mainSlider.value = fov;
        tickSlider.mainSlider.value = serverConfig.TickPerSecond;
        canvasGroup.alpha = 0;
        lastPosition = Vector2.zero;
        menuTransform.localPosition = new Vector2(0, -500);
        menuTransform.gameObject.SetActive(false);
        menuBtn.gameObject.SetActive(true);
        UpdateCamera(fovSlider.mainSlider.value);
    }
    public void CreateWindow(string name, NetworkClientConfig config)
    {
        var playerBtn = Instantiate(playerBtnPrefab, buttonContainer);
        var playerWindow = Instantiate(playerWindowPrefab, windowContainer);
        playerBtn.name = name;
        playerBtn.SetText(name);
        playerWindow.name = name;
        playerWindow.Init(config);
        var windowItem = new WindowItem()
        {
            buttonObject = playerBtn.gameObject,
            windowName = name,
            windowObject = playerWindow.gameObject
        };
        playerBtn.onClick.AddListener(() =>
        {
            windowManager.OpenPanel(name);
        });
        windowManager.windows.Add(windowItem);
    }
    private void OpenMenu()
    {
        if (isTweening) return;
        isTweening = true;
        menuBtn.gameObject.SetActive(false);
        menuTransform.gameObject.SetActive(true);
        var seq = DOTween.Sequence();
        seq.Join(menuTransform.DOScale(originalScale, duration));
        seq.Join(canvasGroup.DOFade(1, duration));
        seq.Join(menuTransform.DOLocalMove(lastPosition, duration));
        seq.OnComplete(() =>
        {
            isTweening = false;
        });
    }
    private void CloseMenu()
    {
        if (isTweening) return;
        isTweening = true;
        var seq = DOTween.Sequence();
        seq.Join(menuTransform.DOScale(0f, duration));
        seq.Join(canvasGroup.DOFade(0, duration));
        lastPosition = menuTransform.localPosition;
        seq.Join(menuTransform.DOLocalMove(lastPosition + Vector2.down * 500, duration));
        seq.OnComplete(() =>
        {
            isTweening = false;
            menuTransform.gameObject.SetActive(false);
            menuBtn.gameObject.SetActive(true);
        });
    }
    private void UpdateCamera(float fov)
    {
        var cameras = game.GetCameras();
        foreach (var cam in cameras)
        {
            cam.fieldOfView = fov;
        }
    }
    public void UpdateCamera()
    {
        var fov = fovSlider.mainSlider.value;
        var cameras = game.GetCameras();
        foreach (var cam in cameras)
        {
            cam.fieldOfView = fov;
        }
    }
    private void UpdateServerTickPerSecond(float tickPerSecond)
    {
        serverConfig.TickPerSecond = (int)tickPerSecond;
    }
}
