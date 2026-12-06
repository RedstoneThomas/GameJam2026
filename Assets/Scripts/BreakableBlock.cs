using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(player.rb.linearVelocity.magnitude>0&&player.currentElement=="ground")Destroy(gameObject);
    }
}
