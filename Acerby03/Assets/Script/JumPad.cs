using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class JumPad : MonoBehaviour
{
    private float jumpPower = 20f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpPower,ForceMode2D.Impulse);
            
        }
        
    }
}
