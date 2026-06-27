using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RpsGamble
{
    public sealed class RpsButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        Image image;
        Color normal;
        Color hover;
        Vector3 scale;
        bool over;

        public void Setup(Color baseColor, Color hoverColor)
        {
            normal = baseColor;
            hover = hoverColor;
            image = GetComponent<Image>();
            if (image != null) image.color = normal;
        }

        void Awake()
        {
            scale = transform.localScale;
            image = GetComponent<Image>();
        }

        public void OnPointerEnter(PointerEventData e)
        {
            over = true;
            transform.localScale = scale * 1.04f;
            if (image != null) image.color = hover;
        }

        public void OnPointerExit(PointerEventData e)
        {
            over = false;
            transform.localScale = scale;
            if (image != null) image.color = normal;
        }

        public void OnPointerDown(PointerEventData e) => transform.localScale = scale * 0.96f;

        public void OnPointerUp(PointerEventData e) => transform.localScale = over ? scale * 1.04f : scale;

        void OnDisable()
        {
            transform.localScale = scale;
            over = false;
            if (image != null) image.color = normal;
        }
    }
}
