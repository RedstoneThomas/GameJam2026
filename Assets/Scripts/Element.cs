using UnityEngine;

public class Element : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch(gameObject.name)
        {
            case "AirGem":
                player.currentElement = "air";
                player.unlockElement("air");
                break;
            case "EarthGem":
                player.currentElement = "ground";
                player.unlockElement("ground");
                break;
            case "WaterGem":
                player.currentElement = "water";
                player.unlockElement("water");
                break;
            case "FireGem":
                player.currentElement = "fire";
                player.unlockElement("fire");
                break;
        }
        Destroy(gameObject);
    }
}
