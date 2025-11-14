using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //‰‘¬‚ğ“ü—Í’l‚Æ‚µ‚Ä€”õ‚µ‚Ü‚·B
    public float speed = 100;
    private Rigidbody rb;

    private void Start()
    {
        // rigidbody‚ğæ“¾
        rb = this.GetComponent<Rigidbody>();
        // —Í‚ğİ’è
        Vector3 force = new Vector3(10.0f, 10.0f, 0.0f) * speed;
        // —Í‚ğ‰Á‚¦‚é
        rb.AddForce(force);
    }
}
