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

    public void SetManager(TargetManager manager)
    {
        this.manager = manager;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Bullet")
        {
            manager.AddScore(10);
            Destroy(gameObject);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Out"))
        {
            manager.Out();
            manager.AddScore(-10);
            Destroy(gameObject);
        }
    }
}
