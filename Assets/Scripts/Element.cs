using UnityEngine;

public class Element : MonoBehaviour
{
    public PlayerMovement player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch(gameObject.name)
        {
            case "AirGem":
                player.setElementVariables("air");
                player.unlockElement("air");
                break;
            case "EarthGem":
                player.setElementVariables("ground");
                player.unlockElement("ground");
                break;
            case "WaterGem":
                player.setElementVariables("water");
                player.unlockElement("water");
                break;
            case "FireGem":
                player.setElementVariables("fire");
                player.unlockElement("fire");
                break;
        }
        Destroy(gameObject);
    }
}
