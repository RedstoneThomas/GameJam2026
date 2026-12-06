using UnityEngine;

public class DeathBarrier : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        player.die("fall");
    }
}
