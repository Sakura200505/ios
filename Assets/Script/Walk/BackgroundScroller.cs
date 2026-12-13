
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("ƒXƒNƒ[ƒ‹‚³‚¹‚é”wŒi")]
    [SerializeField] private RectTransform[] backgrounds;

    [Header("ˆÚ“®‘¬“x")]
    [SerializeField] private float scrollSpeed = 150f;

    private float backgroundWidth;

    private void Start()
    {
        if (backgrounds == null || backgrounds.Length < 2)
        {
            Debug.LogError("”wŒi‚ğ2–‡ˆÈãİ’è‚µ‚Ä‚­‚¾‚³‚¢");
            return;
        }

        backgroundWidth = backgrounds[0].rect.width;
    }

    private void Update()
    {
        if (backgrounds == null || backgrounds.Length < 2)
            return;

        // ”wŒi‚ğ‰E‚ÉˆÚ“®
        foreach (RectTransform bg in backgrounds)
        {
            bg.anchoredPosition +=
                Vector2.right * scrollSpeed * Time.deltaTime;
        }

        // ‰E’[‚Ü‚ÅˆÚ“®‚µ‚½”wŒi‚ğ¶’[‚ÖˆÚ“®
        foreach (RectTransform bg in backgrounds)
        {
            if (bg.anchoredPosition.x >= backgroundWidth)
            {
                float leftmostX = backgrounds[0].anchoredPosition.x;

                foreach (RectTransform other in backgrounds)
                {
                    if (other.anchoredPosition.x < leftmostX)
                    {
                        leftmostX = other.anchoredPosition.x;
                    }
                }

                bg.anchoredPosition = new Vector2(
                    leftmostX - backgroundWidth,
                    bg.anchoredPosition.y
                );
            }
        }
    }
}
