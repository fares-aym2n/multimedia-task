using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class boyMoving : MonoBehaviour
{
    private Rigidbody2D reg;
    int speed = 4;
    int jumb = 10;
    public GameObject sky;
    public GameObject mountains;
    public GameObject ground;
    public GameObject wall;
    public GameObject mainCamera;

    public AudioSource audio;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        reg = GetComponent<Rigidbody2D>();
        int x = 0;
        int y = 0;
        if (Input.GetKey("right"))
        {
            x = speed;
            transform.localScale = new Vector3(4, 4, 1);
            sky.transform.position += Vector3.left * speed * Time.deltaTime*3/2;
            ground.transform.position += Vector3.left * speed * Time.deltaTime*3/2;
            mountains.transform.position += Vector3.left * speed * Time.deltaTime*3/2;
            wall.transform.position += Vector3.left * speed * Time.deltaTime * 3 / 2;
            mainCamera.transform.position += Vector3.left * speed * Time.deltaTime * 3 / 2;

        }
        else if (Input.GetKey("left"))
        {
            x = -speed;
            transform.localScale = new Vector3(-4, 4, 1);
            sky.transform.position += Vector3.right * speed * Time.deltaTime*3/2;
            ground.transform.position += Vector3.right * speed * Time.deltaTime*3/2;
            mountains.transform.position += Vector3.right * speed * Time.deltaTime*3/2;
            wall.transform.position += Vector3.right * speed * Time.deltaTime * 3 / 2;
            mainCamera.transform.position += Vector3.right * speed * Time.deltaTime * 3 / 2;


        }
        else if (Input.GetKey("up"))
        {
            y = jumb;
        }
        else
        {
            y = -jumb;
        }
        reg.AddForce(new Vector2(x, y));
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Target")
        {
            Destroy(collision.gameObject);
            CoinScore.scorValue += 10;
            audio.Play();
        }
        else if (collision.gameObject.tag == "Zombie"){
            CoinScore.scorValue -= 10;
            Destroy(collision.gameObject);

        }
        else if (collision.gameObject.tag == "Door")
        {
            SceneManager.LoadScene("WinnerScene");
        }

    }
}
