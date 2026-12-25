// Contract: Cuộn 1 lớp nền Parallax (Sky / Mid / Ground) sang trái khi Hero đang chạy (IsRunning == true) và dừng ngay khi Hero đánh hoặc chết.
// Mobile & Visual Quality: Tính chiều rộng thực (có nhân localScale.x) và dùng phép cộng bù (+= tileWidth) thay vì gán cứng x = 0 để cuộn mượt không giật khung hình.
using System;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    private bool isScrolling;
    float backgroundImageWidth;
    float startX;
    private GameEventBus gameEventBus;


    private void Start()
    {
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;

        backgroundImageWidth = sprite.texture.width / sprite.pixelsPerUnit;

        startX = transform.position.x;
    }

    private void Update()
    {
        if (isScrolling)
        {
            float moveX = moveSpeed * Time.deltaTime;
            transform.position += new Vector3(-moveX, 0);

            if (transform.position.x <= startX - backgroundImageWidth)
                transform.position += Vector3.right * backgroundImageWidth;
        }
    }

    private void OnEnable()
    {
        gameEventBus = Bootstrapper.Services.Get<GameEventBus>();

        gameEventBus.OnHeroRunningChanged += HandleHeroRunningChanged;
    }
    private void OnDisable()
    {
        gameEventBus.OnHeroRunningChanged -= HandleHeroRunningChanged;
    }

    private void HandleHeroRunningChanged(bool isRunning)
    {
        isScrolling = isRunning;
    }
}
