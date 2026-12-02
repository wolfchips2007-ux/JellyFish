using UnityEngine;

public class jellyyyy : MonoBehaviour
{


    public Sprite[] sprites;
    private int SpriteIndex;
    private SpriteRenderer spriteRenderer;
    public float strength = 6f;
    private Vector3 direction;
    public float gravity = -9.8f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        /* if(Input.GetKeyDown(KeyCode.Space))
         {
             direction = Vector3.up * strength;
         }*/

        
        if (Input.GetKey(KeyCode.Space))
        {
            spriteRenderer.sprite = sprites[1];
        }
        else
        {
            spriteRenderer.sprite = sprites[0];
        }

        // Jump movement omg it jumps like a stupid jelly i love it
        if (Input.GetKeyDown(KeyCode.Space))
        {
            direction = Vector3.up * strength;
        }

        direction.y += gravity * Time.deltaTime;
        transform.position += direction* Time.deltaTime;
    }
    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if(other.GameObject.tag== "Obstacle")
        {
            FindObjectsOfType<GameManager>();
        }
    }*/
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle"))
        {
            FindFirstObjectByType<manager>().GameOver();
        }
        else if (other.gameObject.CompareTag("scoring"))
        {
            FindFirstObjectByType<manager>().IncreaseScore();
        }
    }
}
