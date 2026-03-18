using UnityEngine;

public class TargetScore : MonoBehaviour
{
    public int points = 10; 

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Arrow")) 
        {
            ScoreManager.Instance.AddScore(points); 
            Destroy(collision.gameObject); 
        }
    }
}
