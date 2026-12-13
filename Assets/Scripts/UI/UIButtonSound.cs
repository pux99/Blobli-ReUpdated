using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// Plays a Wwise event when the button is clicked or submitted: <see cref="clickEvent"/> when the
    /// button is interactable, <see cref="disabledClickEvent"/> when it is not.
    /// Button.onClick does not fire for a non-interactable button, so the sound is driven from the
    /// pointer/submit events instead, which the EventSystem still sends to a disabled button.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    [DisallowMultipleComponent]
    public class UIButtonSound : MonoBehaviour, IPointerClickHandler, ISubmitHandler
    {
        [SerializeField] private AK.Wwise.Event clickEvent = new AK.Wwise.Event();
        [SerializeField] private AK.Wwise.Event disabledClickEvent = new AK.Wwise.Event();

        private Selectable _selectable;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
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
            var sound = _selectable.IsInteractable() ? clickEvent : disabledClickEvent;
            if (sound != null && sound.IsValid())
                sound.Post(gameObject);
        }
    }
}
