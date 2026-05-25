using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoScrollText : MonoBehaviour
{
    public RectTransform textTransform;
    public float scrollSpeed = 30f;
    public float resetY = -450f;
    public float endY = 700f;
    public bool loop = true;

    void Update()
    {
        if (textTransform == null) return;

        textTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

        if (textTransform.anchoredPosition.y > endY)
        {
            if (loop)
            {
                textTransform.anchoredPosition = new Vector2(
                    textTransform.anchoredPosition.x,
                    resetY
                );
            }
        }
    }
}
