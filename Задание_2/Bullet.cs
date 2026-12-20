using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    public float damage = 25f;

    [SerializeField] private AudioClip shotSound;
    [SerializeField] private AudioClip hitSound;

    [HideInInspector]
    public string targetTag = "Player";

    [HideInInspector]
    public GameObject owner;

    private AudioSource soundSource;

    private void Start()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            soundSource = mainCamera.GetComponent<AudioSource>();

        PlaySound(shotSound);
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HealthSystem health = other.GetComponentInParent<HealthSystem>();

        if (health == null)
            return;

        if (owner != null && health.gameObject == owner)
            return;

        if (string.IsNullOrEmpty(targetTag) || !health.CompareTag(targetTag))
            return;

        health.TakeDamage(damage);
        PlaySound(hitSound);
        Destroy(gameObject);
    }

    private void PlaySound(AudioClip clip)
    {
        if (soundSource != null && clip != null)
            soundSource.PlayOneShot(clip);
    }
}