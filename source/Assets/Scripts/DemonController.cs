using UnityEngine;

public class DemonController : MonoBehaviour
{
    public float baseSpeed = 3f; 

    private float moveSpeed;
    private Transform heroTransform;

    public void Initialize(Transform target, float speedMultiplier)
    {
        heroTransform = target;
        moveSpeed = baseSpeed * speedMultiplier;
    }

    void Update()
    {
        // Stops moving cleanly if the hero has been destroyed
        if (heroTransform == null) return;

        float step = moveSpeed * Time.deltaTime;
        Vector2 targetPos = new Vector2(heroTransform.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPos, step);

        // Automatically mirrors the demon sprite to face the hero
        float dir = Mathf.Sign(heroTransform.position.x - transform.position.x);
        if (dir != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * dir;
            transform.localScale = scale;
        }
    }
}