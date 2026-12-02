using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ZonaGelo : MonoBehaviour
{
    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            pm.EntrarZonaGelo();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == null) return;
        PlayerMovement pm = other.GetComponent<PlayerMovement>();
        if (pm != null)
        {
            pm.SairZonaGelo();
        }
    }
}
