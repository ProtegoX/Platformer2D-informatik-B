using UnityEngine;

public class JumpBoost : MonoBehaviour
{
    [SerializeField] private float boostForce = 15f;
    [HideInInspector] public bool isBoosted = false;

    private void OnCollisionEnter2D(Collision2D col)
    {
        
        if (col.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in col.contacts)
            {
                Debug.Log($"Contact normal Y: {contact.normal.y}");
                if (contact.normal.y < -0.5f)
                {
                    isBoosted = true;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            isBoosted = false;
    }
}
