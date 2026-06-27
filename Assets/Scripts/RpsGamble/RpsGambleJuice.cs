using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RpsGamble
{
    public sealed class RpsGambleJuice : MonoBehaviour
    {
        [SerializeField] float punchScale = 1.12f;
        [SerializeField] float punchTime = 0.14f;
        [SerializeField] float shakeTime = 0.28f;
        [SerializeField] float panelShake = 16f;
        [SerializeField] float cameraShake = 0.1f;

        RectTransform panelRef;
        Vector2 panelBase;
        Vector2 canvasBase;
        Vector3 camBase;
        Camera cam;

        public void Init(RectTransform panel, RectTransform canvas)
        {
            panelRef = panel;
            if (panel != null) panelBase = panel.anchoredPosition;
            if (canvas != null) canvasBase = canvas.anchoredPosition;
            cam = Camera.main;
            if (cam != null) camBase = cam.transform.localPosition;
        }

        public void Punch(Transform t)
        {
            if (t != null) StartCoroutine(PunchCo(t));
        }

        public void Flash(Image overlay, Color color)
        {
            if (overlay != null) StartCoroutine(FlashCo(overlay, color));
        }

        public void Shake(float power = 1f)
        {
            StartCoroutine(ShakeCo(power));
        }

        public void Tint(Image img, Color to, float time = 0.2f)
        {
            if (img != null) StartCoroutine(TintCo(img, to, time));
        }

        public IEnumerator CountText(TMP_Text label, int from, int to, float time = 0.3f)
        {
            if (label == null) yield break;
            if (from == to) { label.text = to.ToString(); yield break; }

            var elapsed = 0f;
            while (elapsed < time)
            {
                elapsed += Time.unscaledDeltaTime;
                var v = Mathf.RoundToInt(Mathf.Lerp(from, to, elapsed / time));
                label.text = v.ToString();
                yield return null;
            }

            label.text = to.ToString();
        }

        IEnumerator PunchCo(Transform t)
        {
            var start = t.localScale;
            var peak = start * punchScale;
            var half = punchTime * 0.5f;
            for (var e = 0f; e < half; e += Time.unscaledDeltaTime)
            {
                t.localScale = Vector3.Lerp(start, peak, e / half);
                yield return null;
            }

            for (var e = 0f; e < half; e += Time.unscaledDeltaTime)
            {
                t.localScale = Vector3.Lerp(peak, start, e / half);
                yield return null;
            }

            t.localScale = start;
        }

        IEnumerator FlashCo(Image overlay, Color color)
        {
            overlay.color = new Color(color.r, color.g, color.b, 0.45f);
            for (var e = 0f; e < 0.22f; e += Time.unscaledDeltaTime)
            {
                var a = Mathf.Lerp(0.45f, 0f, e / 0.22f);
                overlay.color = new Color(color.r, color.g, color.b, a);
                yield return null;
            }

            overlay.color = new Color(0f, 0f, 0f, 0f);
        }

        IEnumerator ShakeCo(float power)
        {
            for (var e = 0f; e < shakeTime; e += Time.unscaledDeltaTime)
            {
                var d = 1f - e / shakeTime;
                var offset = Random.insideUnitCircle * panelShake * d * power;

                if (panelRef != null)
                    panelRef.anchoredPosition = panelBase + offset;

                if (cam != null)
                {
                    var cOff = Random.insideUnitCircle * cameraShake * d * power;
                    cam.transform.localPosition = camBase + new Vector3(cOff.x, cOff.y, 0f);
                }

                yield return null;
            }

            if (panelRef != null) panelRef.anchoredPosition = panelBase;
            if (cam != null) cam.transform.localPosition = camBase;
        }

        public IEnumerator ShakePanel(RectTransform panel, float power = 1f)
        {
            if (panel == null) yield break;
            for (var e = 0f; e < shakeTime; e += Time.unscaledDeltaTime)
            {
                var d = 1f - e / shakeTime;
                panel.anchoredPosition = panelBase + Random.insideUnitCircle * panelShake * d * power;
                yield return null;
            }

            panel.anchoredPosition = panelBase;
        }

        IEnumerator TintCo(Image img, Color to, float time)
        {
            var from = img.color;
            for (var e = 0f; e < time; e += Time.unscaledDeltaTime)
            {
                img.color = Color.Lerp(from, to, e / time);
                yield return null;
            }

            img.color = to;
        }
    }
}
