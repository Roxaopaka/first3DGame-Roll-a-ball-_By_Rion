using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    private float movementX;
    private float movementY;

    public float speed;

    public TextMeshProUGUI countText;

    public TextMeshProUGUI winText;
    public int score =0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 10;
        countText.text = "Score:";
        winText.text = "";
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementData = movementValue.Get<Vector2>();
        movementX = movementData.x*speed;
        movementY = movementData.y*speed;
    }

    void FixedUpdate()
    {
        rb.AddForce(movementX,0.0f,movementY);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            score++;
            countText.text = "Score:" + score.ToString();
            
        }

        if (score == 8)
        {
            winText.text = "YOU WIN!";
            
        }
        if (other.gameObject.CompareTag("ENEMY"))
        {
            winText.text = "YOU LOSE!";
            Destroy(this.gameObject);
        }
    }
    
}
