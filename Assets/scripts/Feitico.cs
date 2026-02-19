using UnityEngine;

public class Feitico : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public float velocidade;
   private Rigidbody2D rb;
   
   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.right * velocidade, ForceMode2D.Impulse);
        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        

    }
}
