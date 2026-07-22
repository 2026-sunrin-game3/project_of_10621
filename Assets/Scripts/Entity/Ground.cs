using System.Collections;
using UnityEngine;

public class Ground : MonoBehaviour
{
    [Header("흔들기 설정")]
    [SerializeField] private int shakeCount = 3;
    [SerializeField] private float initialMagnitude = 0.5f;
    [SerializeField] private float dampingRate = 0.3f;
    [SerializeField] private float shakeSpeed = 0.05f;

    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = transform.position;
    }

    private void Start()
    {
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            EntityHealth playerHealth = player.GetComponent<EntityHealth>();
            if (playerHealth != null)
            {
                playerHealth.OnDeath(OnEntityDeath);
            }
        }

        Enemy[] enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            EntityHealth enemyHealth = enemy.GetComponent<EntityHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.OnDeath(OnEntityDeath);
            }
        }
    }

    private void OnEntityDeath(EntityHealth.Context ctx)
    {
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float currentMagnitude = initialMagnitude;

        for (int i = 0; i < shakeCount; i++)
        {
            float x = Random.Range(-1f, 1f) * currentMagnitude;
            float y = Random.Range(-1f, 1f) * currentMagnitude;
            transform.position = originalPosition + new Vector3(x, y, 0f);

            yield return new WaitForSeconds(shakeSpeed);

            currentMagnitude *= dampingRate;
        }

        transform.position = originalPosition;
    }
}