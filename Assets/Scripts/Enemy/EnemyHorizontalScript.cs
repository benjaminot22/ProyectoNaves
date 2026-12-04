using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyHorizontalScript : MonoBehaviour
{
    public float velocidad = 2f;
    private int direccion = -1;

    public int valororbe = 50;

    void Update()
    {

        transform.Translate(new Vector2(direccion * velocidad * Time.deltaTime, 0));
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player") == false)
        {

            direccion = direccion * -1;
            if (direccion > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }

            if (direccion < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
        else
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