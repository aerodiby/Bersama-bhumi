using UnityEngine;
public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float maxRange = 12f;
    [SerializeField] private LayerMask destroyLayer;
    private Vector3 startPosition;
    public Rigidbody2D rb;
    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime); //buat bulletnya gerak

        if (Vector3.Distance(startPosition, transform.position) >= maxRange) // ancur kalo lewat jarak maks
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
            Destroy(gameObject); // kalo nabrak ap aj nanti ancur
    }
}
