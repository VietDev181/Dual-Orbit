using System;
using UnityEngine;

public enum BallColor { Red, Blue }

[RequireComponent(typeof(Collider2D))]
public class Obstacle : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Sprite blueSprite;

    private BallColor color;
    private Vector3 target;
    private float speed;
    private Action<bool> onResolved;
    private bool resolved;

    public void Setup(BallColor color, Vector3 target, float speed, Action<bool> onResolved)
    {
        this.color = color;
        this.target = target;
        this.speed = speed;
        this.onResolved = onResolved;

        if (spriteRenderer != null)
            spriteRenderer.sprite = color == BallColor.Red ? redSprite : blueSprite;
    }

    private void Update()
    {
        if (resolved) return;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (resolved) return;

        BallColor? hit = null;
        if (other.CompareTag("BallRed")) hit = BallColor.Red;
        else if (other.CompareTag("BallBlue")) hit = BallColor.Blue;

        if (hit == null) return;

        resolved = true;
        bool correct = hit.Value == color;
        onResolved?.Invoke(correct);
        Destroy(gameObject);
    }
}
