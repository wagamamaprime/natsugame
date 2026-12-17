
using UnityEngine;
using UnityEngine.UI;

public class FallingImageManager : MonoBehaviour
{
    [Header("画像")]
    public Sprite[] sprites;
    public GameObject fallingImagePrefab;
    public RectTransform container;

    [Header("生成設定")]
    public float spawnInterval = 0.5f;
    public int maxImages = 25;

    [Header("落下速度")]
    public float minFallSpeed = 80f;
    public float maxFallSpeed = 220f;

    [Header("回転速度")]
    public float minRotationSpeed = 20f;
    public float maxRotationSpeed = 180f;

    [Header("画像サイズ")]
    public float minSize = 40f;
    public float maxSize = 100f;

    private float spawnTimer;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;

            if (container.childCount < maxImages)
                SpawnImage();
        }
    }

    void SpawnImage()
    {
        if (sprites == null || sprites.Length == 0)
            return;

        if (fallingImagePrefab == null || container == null)
            return;

        float width = container.rect.width;
        float height = container.rect.height;

        GameObject obj = Instantiate(
            fallingImagePrefab, container
        );

        RectTransform rect = obj.GetComponent<RectTransform>();

        float size = Random.Range(minSize, maxSize);
        rect.sizeDelta = new Vector2(size, size);

        Sprite sprite = sprites[
            Random.Range(0, sprites.Length)
        ];

        FallingImage falling =
            obj.GetComponent<FallingImage>();

        falling.Initialize(
            sprite,
            Random.Range(minFallSpeed, maxFallSpeed),
            Random.Range(minRotationSpeed, maxRotationSpeed),
            Random.Range(-width / 2f, width / 2f),
            height / 2f + size,
            -height / 2f - size
        );
    }
}
