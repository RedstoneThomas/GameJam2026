using UnityEngine;

public class WindKill : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player.currentElement == "fire") player.die("air");
    }
}
