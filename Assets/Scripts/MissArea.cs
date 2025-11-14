using UnityEngine;

public class MissArea : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Ball"))
        {
            Debug.Log("ミス");

            // ボールを削除
            Destroy(other.gameObject);
           
            // GameManagerがあれば呼び出す
            if(gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }
}
