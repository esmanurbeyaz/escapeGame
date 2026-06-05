using UnityEngine;

public class TrapTile : MonoBehaviour
{
    public ParticleSystem explosionEffect;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Bir şey tuzağa değdi: " + other.name);

        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player tuzağa bastı!");

            triggered = true;

            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("Explosion Effect bağlı değil!");
            }

            ItemCollector collector = other.GetComponent<ItemCollector>();

            if (collector != null)
            {
                collector.CanAzalt(collector.canSayisi);
            }
            else
            {
                Debug.LogWarning("Player üzerinde ItemCollector yok!");
            }

            Destroy(gameObject);
        }
    }
}