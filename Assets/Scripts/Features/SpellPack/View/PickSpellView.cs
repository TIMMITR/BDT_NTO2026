using System;
using Configs;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Features.SpellPack.View
{
    public sealed class PickSpellView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button pickButton;
        [SerializeField] private Image icon;
        [SerializeField] private float hoverDelay = 0.5f;
        [SerializeField] private float selectedScale = 1.5f;
        [SerializeField] private float animationDuration = 0.25f;
        [SerializeField] private float usedAlpha = 0.5f;

        private SpellConfigSo _spell;
        private Tween _delay;
        private bool _isHovered;

        private CanvasGroup _canvasGroup;
        private Vector3 _idleScale;
        private Vector2 _iconBaseSize;
        private Sequence _animation;
        private bool _isInitialized;

        public event Action clicked;
        public event Action<SpellConfigSo> tooltipRequested;
        public event Action tooltipCancelled;

        private void Awake()
        {
            pickButton.onClick.AddListener(OnClick);
        }

        public void Bind(SpellConfigSo spell, bool selected, bool used)
        {
            Initialize();
            CancelHover();

            _spell = spell;
            gameObject.SetActive(spell != null);

            var usable = spell != null && !used;
            pickButton.interactable = usable;
            _canvasGroup.alpha = used ? usedAlpha : 1f;
            _canvasGroup.interactable = usable;

            if (icon != null)
            {
                icon.sprite = spell != null ? spell.Icon : null;
                icon.enabled = icon.sprite != null;
                icon.rectTransform.sizeDelta = _iconBaseSize * (spell != null ? spell.IconScale : 1f);
            }

            SetSelected(spell != null && selected);
        }

        public void Clear()
        {
            Bind(null, false, false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_spell == null)
                return;

            CancelHover();
            _isHovered = true;
            _delay = Tween.Delay(this, hoverDelay, view => view.RequestTooltip(), useUnscaledTime: true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CancelHover();
        }

        private void RequestTooltip()
        {
            if (_isHovered && _spell != null)
                tooltipRequested?.Invoke(_spell);
        }

        private void OnClick()
        {
            if (_spell != null)
                clicked?.Invoke();
        }

        private void SetSelected(bool selected)
        {
            StopAnimation();

            var targetScale = selected ? _idleScale * selectedScale : _idleScale;

            if (selected)
                transform.SetAsLastSibling();

            if (!gameObject.activeInHierarchy)
            {
                transform.localScale = targetScale;
                return;
            }

            var ease = selected ? Ease.OutBack : Ease.OutQuad;

            _animation = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(transform, targetScale, animationDuration, ease));
        }

        private void Initialize()
        {
            if (_isInitialized)
                return;

            _idleScale = transform.localScale;
            if (icon != null)
                _iconBaseSize = icon.rectTransform.sizeDelta;
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            _isInitialized = true;
        }

        private void StopAnimation()
        {
            if (_animation.isAlive)
                _animation.Stop();
            _animation = default;
        }

        private void CancelHover()
        {
            _isHovered = false;
            if (_delay.isAlive)
                _delay.Stop();
            _delay = default;
            tooltipCancelled?.Invoke();
        }

        private void OnDisable()
        {
            CancelHover();
            StopAnimation();
        }

        private void OnDestroy()
        {
            if (_delay.isAlive)
                _delay.Stop();
            StopAnimation();
            pickButton.onClick.RemoveListener(OnClick);
        }
    }
}
