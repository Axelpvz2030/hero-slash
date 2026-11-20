using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public float lifetime = 0.25f;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayPuffSound();
        }

        Destroy(gameObject, lifetime);
    }
}