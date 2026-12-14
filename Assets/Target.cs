using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] TargetManager manager;
    public int score = 10;
    public float speed;

    private void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = Vector3.down * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Bullet")
        {
            //manager.AddScore(score);
            Destroy(gameObject);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Out"))
        {
            manager.Out();
        }
    }
}
