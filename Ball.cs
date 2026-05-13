using UnityEngine;

public class Ball : MonoBehaviour
{
    [HideInInspector] public Transform carrier;
    private Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        if (carrier != null)
            transform.position = carrier.position + carrier.right * 0.5f; // offset to side
    }

    public void GetPickedUp(Transform player)
    {
        carrier = player;
        rb.simulated = false; // disable physics while carried
    }

    public void Drop()
    {
        carrier = null;
        rb.simulated = true;
    }

    public void Throw(Vector2 direction, float force)
    {
        Drop();
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }
}