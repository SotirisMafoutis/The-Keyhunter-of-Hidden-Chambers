using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 0;
    public string ownerTag = "Player";

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(ownerTag)) return;

        if (ownerTag == "Enemy")
        {
            PlayerHealth ph = collision.collider.GetComponentInParent<PlayerHealth>();
            if (ph != null)
            {
                // Τσέκαρε HitBox στον player
                HitBox hitBox = collision.collider.GetComponent<HitBox>();
                float multiplier = hitBox != null ? hitBox.GetMultiplier() : 1f;
                float finalDamage = damage * multiplier;
                ph.TakeDamage(finalDamage);

                string part = hitBox != null ? hitBox.bodyPart.ToString() : "Body";
                Debug.Log($"Player hit in {part}! Damage: {finalDamage}");
            }
        }

        Destroy(gameObject);
    }
}