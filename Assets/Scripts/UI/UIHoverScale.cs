using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    /// <summary>
    /// Plays the hover sound one step further up a pentatonic scale on every pointer
    /// enter, wrapping back to the root once the top of the scale is reached.
    /// Unity only decides which step we are on; the pitch of each step lives in the
    /// HoverStep RTPC curve inside Wwise.
    /// </summary>
    [DisallowMultipleComponent]
    public class UIHoverScale : MonoBehaviour, IPointerEnterHandler
    {
        private const string RtpcName = "HoverStep";

        [SerializeField] private AK.Wwise.Event hoverEvent = new AK.Wwise.Event();

        [Tooltip("Number of notes before the scale starts over. Must match the last point of the HoverStep curve in Wwise.")]
        [SerializeField] private int steps = 5;

        [Tooltip("Prints every hover to the Console. Turn off once the scale is confirmed.")]
        [SerializeField] private bool logToConsole = false;

        // Shared by every control so the scale keeps climbing across buttons.
        private static int _step;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverEvent == null || !hoverEvent.IsValid())
            {
                if (logToConsole)
                    Debug.LogWarning($"[HoverScale] {name}: no Event assigned.", this);
                return;
            }

            // Global on purpose: a per-object value would give every button its own counter.
            AKRESULT result = AkSoundEngine.SetRTPCValue(RtpcName, _step);
            uint playingId = hoverEvent.Post(gameObject);

            if (logToConsole)
                Debug.Log($"[HoverScale] {name}  step={_step}  SetRTPC={result}  playingId={playingId}", this);

            _step = (_step + 1) % Mathf.Max(steps, 1);
        }
    }
}
