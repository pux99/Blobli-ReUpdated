using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// Plays click feedback based on whether the control or its action accepts the interaction.
    /// Pointer and submit handlers also receive attempts on non-interactable controls.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    [DisallowMultipleComponent]
    public class UIButtonSound : MonoBehaviour, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField] private AK.Wwise.Event clickEvent = new AK.Wwise.Event();
        [SerializeField] private AK.Wwise.Event disabledClickEvent = new AK.Wwise.Event();

        private Selectable _selectable;
        private bool _usesClickResult;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
        }

        public void BindClickResult(Button button, Func<bool> tryClick)
        {
            _usesClickResult = true;
            button.onClick.AddListener(() => PostClickSound(tryClick()));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            PlayClick();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            PlayClick();
        }

        private void PlayClick()
        {
            bool interactable = _selectable.IsInteractable();
            if (!_usesClickResult || !interactable)
                PostClickSound(interactable);
        }

        private void PostClickSound(bool accepted)
        {
            var sound = accepted ? clickEvent : disabledClickEvent;
            if (sound != null && sound.IsValid())
                sound.Post(gameObject);
        }
    }
}
