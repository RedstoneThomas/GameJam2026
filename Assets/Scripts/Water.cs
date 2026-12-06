using UnityEngine;

public class Water : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player.currentElement == "ground" || player.currentElement == "fire") player.die("water");
    }
}
