using UnityEngine;

public class CombatHitbox : MonoBehaviour
{
    public bool isSword = true; // True for SwordHitbox, False for BackHurtbox
    public GameObject puffPrefab;
    private HeroController hero;

    void Start()
    {
        hero = GetComponentInParent<HeroController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Demon")) return;

        if (isSword)
        {
            if (puffPrefab != null)
            {
                Instantiate(puffPrefab, other.transform.position, Quaternion.identity);
            }
            Destroy(other.gameObject);
        }
        else
        {
            hero.Die();
        }
    }
}