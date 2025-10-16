using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float moveSpeed;

    GameController temp_GC;

    // Start is called before the first frame update
    void Start()
    {
        temp_GC = FindObjectOfType<GameController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Vector3.left = (-1, 0, 0)
        transform.position = transform.position + Vector3.left * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SenceLimit"))
        {
            temp_GC.IncrementScore();

            Destroy(gameObject);
        }
    }


}
