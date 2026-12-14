using UnityEngine;

public class Suicide : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Bullet"))
        {
            Application.Quit();
        }
    }
}
