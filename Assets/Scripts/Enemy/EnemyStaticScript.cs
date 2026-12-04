using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyStaticScript : MonoBehaviour
{
    public int valororbe = 50;
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player") == true)
        {
            SceneManager.LoadScene("GameOver");
        }

        if (collision.gameObject.CompareTag("Bullet") == true)
        {
            GameManager.instance.SumarOrbe(valororbe);
            Destroy(gameObject);
        }

    }

}