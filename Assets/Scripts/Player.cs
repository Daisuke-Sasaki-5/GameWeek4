using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("プレイヤーバー移動速度")]
    [SerializeField] public float speed;
    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            if(this.transform.position.x > -2.7) 
            this.transform.position += Vector3.left * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            if (this.transform.position.x < 3.6)
                this.transform.position += Vector3.right * speed * Time.deltaTime;
        }
    }
}
