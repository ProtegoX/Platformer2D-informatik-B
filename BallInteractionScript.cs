using UnityEngine;

public class PlayerBallInteraction : MonoBehaviour
{
    [SerializeField] private KeyCode interactKey;
    [SerializeField] private float throwForce = 8f;
    [SerializeField] private bool canThrow;   // true for Red
    [SerializeField] private bool canCarry;   // true for Blue

    private Ball ballInRange;
    private Ball carriedBall;

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
            Interact();
    }

    void Interact()
    {
        // If already carrying, drop or throw
        if (carriedBall != null)
        {
            if (canThrow)
            {
                Vector2 throwDir = new Vector2(transform.localScale.x, 0.5f).normalized;
                carriedBall.Throw(throwDir, throwForce);
            }
            else
            {
                carriedBall.Drop();
            }
            carriedBall = null;
            return;
        }

        // Pick up if a ball is nearby and this player is allowed to carry
        if (ballInRange != null && ballInRange.carrier == null && canCarry)
        {
            carriedBall = ballInRange;
            carriedBall.GetPickedUp(transform);
        }

        // Red can throw a ball that Blue is currently carrying
        if (ballInRange != null && ballInRange.carrier != null && canThrow)
        {
            carriedBall = ballInRange;
            ballInRange.carrier = transform; // steal carry
            carriedBall = ballInRange;
            carriedBall.GetPickedUp(transform);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Ball>(out Ball b))
            ballInRange = b;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<Ball>(out Ball b) && b == ballInRange)
            ballInRange = null;
    }
}