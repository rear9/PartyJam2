using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// controls the phone menu, player movement locking, transitions and button feedback
public class PauseMenu : MonoBehaviour
{
    private class ButtonVisual // baseline scale and pointer state per button
    {
        public Button Button;
        public Vector3 BaseScale;
        public bool IsHovered;
        public bool IsPressed;
    }

    [Header("Menu References")]
    [SerializeField] private RectTransform _phoneMenu;
    [SerializeField] private Button[] _menuButtons;

    [Header("Player References")]
    [SerializeField] private Behaviour _playerMovement;
    [SerializeField] private Rigidbody2D _playerRigidbody;

    [Header("Phone Transition")]
    [SerializeField] private Vector2 _enabledPosition = Vector2.zero;
    [SerializeField] private float _offscreenY = -1080f; // using 1080p screen height is inaccurate here (1920x1200 screens might look different in a bad way)
    [SerializeField, Min(0.01f)] private float _transitionDuration = 0.75f;

    [Header("Button Feedback")]
    [SerializeField, Min(1f)] private float _hoverScaleMultiplier = 1.08f;
    [SerializeField, Min(0.1f)] private float _buttonScaleSpeed = 14f;

    [Header("UI Audio")] // adapted from personal AudioManager
    [SerializeField] private AudioSource _uiAudioSource;
    [SerializeField] private AudioClip _hoverClip;
    [SerializeField] private AudioClip _clickClip;
    [SerializeField] private Vector2 _hoverPitchRange = new(0.95f, 1.05f);
    [SerializeField] private Vector2 _hoverVolumeRange = new(0.8f, 1f);
    [SerializeField] private Vector2 _clickPitchRange = new(0.95f, 1.05f);
    [SerializeField] private Vector2 _clickVolumeRange = new(0.9f, 1f);

    private readonly Dictionary<Button, ButtonVisual> _buttons = new();
    private CanvasGroup _phoneCanvasGroup;
    private RigidbodyConstraints2D _defaultConstraints;
    private bool _isOpen = true;
    private bool _hasStartedGame;
    private bool _isTransitioning;

    private void Awake() // init variables
    {
        _phoneMenu.gameObject.SetActive(true);
        _phoneMenu.anchoredPosition = _enabledPosition;
        _phoneCanvasGroup = _phoneMenu.GetComponent<CanvasGroup>();
        if (_phoneCanvasGroup == null) _phoneCanvasGroup = _phoneMenu.gameObject.AddComponent<CanvasGroup>();
        _phoneCanvasGroup.alpha = 1f; // movement only, never faded

        _defaultConstraints = _playerRigidbody.constraints;
        SetPhoneInput(true);
        SetPlayerPaused(true);
        InitialiseButtons();
    }

    private void Update()
    {
        UpdateButtonScales();
        if (_hasStartedGame && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) SetPhoneOpen(!_isOpen); // locked until first play
    }

    public void OnPlayPressed()
    {
        _hasStartedGame = true; // menu now declared to have pause functionality instead
        SetPhoneOpen(false);
    }

    public void OnQuitPressed()
    {
        if (!_isTransitioning) StartCoroutine(QuitRoutine());
    }

    private IEnumerator QuitRoutine() // fade to black, then exit
    {
        _isTransitioning = true; // block escape and repeat clicks
        SetPhoneInput(false);
        yield return TransitionHandler.Instance.FadeOut();
        #if UNITY_EDITOR // regular quit func
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

    private void SetPhoneOpen(bool open) // unlock input before moving the phone so it doesn't feel clunky (UX adjustment)
    {
        if (_isTransitioning) return;
        _isOpen = open;
        SetPlayerPaused(open);
        SetPhoneInput(false);
        StartCoroutine(AnimatePhone(open));
    }

    private IEnumerator AnimatePhone(bool open) // ease the phone, then settle active state & input
    {
        _isTransitioning = true;
        if (open)
        {
            _phoneMenu.anchoredPosition = new Vector2(_enabledPosition.x, _offscreenY);
            _phoneMenu.gameObject.SetActive(true);
        }

        Vector2 start = _phoneMenu.anchoredPosition;
        Vector2 target = new(_enabledPosition.x, open ? _enabledPosition.y : _offscreenY);
        for (float t = 0f; t < _transitionDuration; t += Time.unscaledDeltaTime)
        {
            _phoneMenu.anchoredPosition = Vector2.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t / _transitionDuration));
            yield return null;
        }

        _phoneMenu.anchoredPosition = target; // exact final position
        _phoneMenu.gameObject.SetActive(open);
        SetPhoneInput(open);
        _isTransitioning = false;
    }

    private void SetPlayerPaused(bool paused) // movement off & rigidbody frozen while paused
    {
        _playerMovement.enabled = !paused;
        _playerRigidbody.constraints = paused ? RigidbodyConstraints2D.FreezeAll : _defaultConstraints;
        _playerRigidbody.linearVelocity = Vector2.zero;
        _playerRigidbody.angularVelocity = 0f;
    }

    private void SetPhoneInput(bool inputEnabled) // clear hover state while input is off
    {
        _phoneCanvasGroup.interactable = _phoneCanvasGroup.blocksRaycasts = inputEnabled;
        if (inputEnabled) return;
        foreach (ButtonVisual visual in _buttons.Values) visual.IsHovered = visual.IsPressed = false;
    }

    private void InitialiseButtons()
    {
        foreach (Button button in _menuButtons)
        {
            _buttons.Add(button, new ButtonVisual { Button = button, BaseScale = button.transform.localScale });
            button.onClick.AddListener(PlayClick);
        }
    }

    public void OnButtonEnter(Button button) // hover sound once per entry, wired in each EventTrigger
    {
        ButtonVisual visual = _buttons[button];
        if (visual.IsHovered || !_phoneCanvasGroup.interactable || !button.IsInteractable()) return;
        visual.IsHovered = true;
        PlayUISound(_hoverClip, _hoverPitchRange, _hoverVolumeRange);
    }

    public void OnButtonExit(Button button)
    {
        ButtonVisual visual = _buttons[button];
        visual.IsHovered = visual.IsPressed = false;
    }

    public void OnButtonDown(Button button) => _buttons[button].IsPressed = true;

    public void OnButtonUp(Button button) => _buttons[button].IsPressed = false;

    private void PlayClick() => PlayUISound(_clickClip, _clickPitchRange, _clickVolumeRange);

    private void UpdateButtonScales() // ease each button toward its hover or base scale
    {
        float t = 1f - Mathf.Exp(-_buttonScaleSpeed * Time.unscaledDeltaTime);
        foreach (ButtonVisual visual in _buttons.Values)
        {
            bool enlarged = _phoneCanvasGroup.interactable && visual.IsHovered && !visual.IsPressed;
            Transform rect = visual.Button.transform;
            rect.localScale = Vector3.Lerp(rect.localScale, visual.BaseScale * (enlarged ? _hoverScaleMultiplier : 1f), t);
        }
    }

    private void PlayUISound(AudioClip clip, Vector2 pitchRange, Vector2 volumeRange)
    {
        if (_uiAudioSource == null || clip == null) return;
        _uiAudioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        _uiAudioSource.PlayOneShot(clip, Random.Range(volumeRange.x, volumeRange.y));
    }
}