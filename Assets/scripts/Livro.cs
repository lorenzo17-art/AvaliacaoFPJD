using UnityEngine;

public class Livro : MonoBehaviour
{
    int mana = 10;
    public GameObject bola;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && (mana < 0)){
        Instantiate(bola, transform.position, Quaternion.identity);
        mana--;
        Debug.Log("mana restante: " + mana);
        }
        if (Input.GetKeyDown(KeyCode.Space) && (mana == 0)){;
        Debug.Log("Sem Mana! Beba uma poção (R).");
        }
        if (Input.GetKeyDown(KeyCode.R) && (mana == 0)){;
            mana = 10; 
            Debug.Log("Mana Restaurada!");
        }
    }
}
