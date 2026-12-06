using UnityEngine;

public class flammable : MonoBehaviour
{
    public PlayerMovement player;
    private int burnTimer = -1;
    public Object fire;
    private Object fireInstance;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player.fireDashingCounter > 0)
        {
            Instantiate(fire, this.transform);
            burnTimer = 1000;
        }
    }
    private void Update()
    {
        if(burnTimer>0)burnTimer--;
        if (burnTimer == 0)
        {
            Destroy(gameObject);
        }
    }
}
