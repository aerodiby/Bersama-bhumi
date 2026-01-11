using UnityEngine;

public class JetPack : MonoBehaviour
{
    [SerializeField] private float fuel = 100f;
    [SerializeField] private Rigidbody2D rb;


    private float maxFuel = 100f;
    private float fuelConspumption = 20f;
    private float thrustPower = 2f;
    private bool isFlying;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Fly();
        Refuel();
    }

    void Fly()
    {
        if (fuel > 0 && Input.GetKey(KeyCode.E))
        {
            fuel -= fuelConspumption * Time.deltaTime;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, thrustPower);
            isFlying = true;
        }

        else
        {
            isFlying = false;
        }
    }

    void Refuel()
    {
        if (fuel < maxFuel && !isFlying && fuel < maxFuel)
        {
            if (fuel > maxFuel)
            {
                fuel = maxFuel;
            }

            if (fuel <= 0)
            {
                fuel += 0.01f * fuelConspumption * Time.deltaTime;
            }
            else
            {
                fuel += 0.3f * fuelConspumption * Time.deltaTime;

            }
        }
    }
}
