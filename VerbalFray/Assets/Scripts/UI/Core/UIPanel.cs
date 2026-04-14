using UnityEngine;
using System.Collections;

namespace VerbalFray.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIPanel : MonoBehaviour
    {
        [Header("Panel Settings")]
        [SerializeField] private bool hideOnStart = true;
        [SerializeField] private float fadeDuration = 0.3f;

        protected CanvasGroup canvasGroup;

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (hideOnStart) HideImmediate();
        }

        public virtual void Show()
        {
            StopAllCoroutines();
            StartCoroutine(FadePanel(1f));
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
            OnPanelOpened();
        }

        public virtual void Hide()
        {
            StopAllCoroutines();
            StartCoroutine(FadePanel(0f));
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
            OnPanelClosed();
        }

        public void HideImmediate()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private IEnumerator FadePanel(float targetAlpha)
        {
            float startAlpha = canvasGroup.alpha;
            float time = 0;

            while (time < fadeDuration)
            {
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
                time += Time.deltaTime;
                yield return null;
            }

            canvasGroup.alpha = targetAlpha;
        }

        protected virtual void OnPanelOpened() { }
        protected virtual void OnPanelClosed() { }
    }
}
