using DG.Tweening;
using Michsky.MUIP;
using UnityEngine;
using UnityEngine.Events;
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
    [SerializeField] private World world;
    [SerializeField] private Config config;
    [SerializeField] private SliderManager fpsSlider;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Transform windowContainer;

    [SerializeField] private ButtonManager playerBtnPrefab;
    [SerializeField] private PlayerWindow playerWindowPrefab;
    private Vector2 lastPosition;
    private Vector2 originalScale;
    private bool isTweening;

    private void Start()
    {
        fovSlider.mainSlider.onValueChanged.AddListener(UpdateCamera);
        fpsSlider.mainSlider.onValueChanged.AddListener(UpdateServerFPS);
        closeBtn.onClick.AddListener(CloseMenu);
        menuBtn.onClick.AddListener(OpenMenu);
        originalScale = menuTransform.localScale;
        SetInitState();
    }

    private void SetInitState()
    {
        fovSlider.mainSlider.value = config.FOV;
        fpsSlider.mainSlider.value = config.ServerFPS;
        canvasGroup.alpha = 0;
        lastPosition = Vector2.zero;
        menuTransform.localPosition = new Vector2(0, -500);
        menuTransform.gameObject.SetActive(false);
        menuBtn.gameObject.SetActive(true);
        UpdateCamera(fovSlider.mainSlider.value);
        UpdateServerFPS(fpsSlider.mainSlider.value);
        for (int i = 0; i < config.InitPlayer; i++)
        {
            var playerBtn = Instantiate(playerBtnPrefab, buttonContainer);
            var playerWindow = Instantiate(playerWindowPrefab, windowContainer);
            var name = $"Player {i+1}";
            playerBtn.name = name;
            playerBtn.SetText(name);
            playerWindow.name = name;
            var windowItem = new WindowManager.WindowItem()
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
        var cameras = world.GetCameras();
        foreach (var cam in cameras)
        {
            cam.fieldOfView = fov;
        }
    }
    private void UpdateServerFPS(float fps)
    {
    }
}
