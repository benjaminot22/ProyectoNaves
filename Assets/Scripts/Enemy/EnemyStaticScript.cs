using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyStaticScript : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player") == true)
        {
            SceneManager.LoadScene("GameOver");

        }

        else
        {
            Destroy(gameObject);

        }
    }

}