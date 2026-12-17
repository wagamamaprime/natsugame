
using UnityEngine;
using UnityEngine.UI;

public class FallingImage : MonoBehaviour
{
    private RectTransform rectTransform;

    private float fallSpeed;
    private float rotationSpeed;
    private float screenBottom;

    public void Initialize(
        Sprite sprite,
        float speed,
        float rotateSpeed,
        float startX,
        float startY,
        float bottomY)
    {
        rectTransform = GetComponent<RectTransform>();

        Image image = GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;

        fallSpeed = speed;
        rotationSpeed = rotateSpeed;
        screenBottom = bottomY;

        rectTransform.anchoredPosition =
            new Vector2(startX, startY);

        // 画像の回転方向もランダム
        if (Random.value < 0.5f)
            rotationSpeed *= -1f;
    }

    void Update()
    {
        // 移動方向は必ず真下
        rectTransform.anchoredPosition +=
            Vector2.down * fallSpeed * Time.deltaTime;

        // 回転速度は個別に設定
        rectTransform.Rotate(
            0f, 0f, rotationSpeed * Time.deltaTime
        );

        if (rectTransform.anchoredPosition.y < screenBottom)
        {
            Destroy(gameObject);
        }
    }
}
