using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _SpriteRenderer;
   
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    [SerializeField] private float _kickCooldown;
    private float _kickTime;
    private bool _facingLeft;
    [SerializeField] private Sprite jumpSprite;
    [SerializeField] private bool _isGrounded;
    private float kickingTimer;
    private bool kick;
    [SerializeField] private float _lifetimeSeconds;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 
    private void Update()
    {
        // move player left + right
        if ( (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) || (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) )
        {
           
            _rigidbody.linearVelocity = new Vector2
           (
                Input.GetAxis("Horizontal") * _speed,
               _rigidbody.linearVelocity.y
           );
            _animator.SetBool("walking", true);
        }
        else
        {
            _animator.SetBool("walking", false);
        }

        /*if (Input.GetKey(KeyCode.LeftArrow))
        {

           
            
            _rigidbody.linearVelocity = new Vector2
          (
            Input.GetAxis("Horizontal") * _speed,
               _rigidbody.linearVelocity.y
         );
            
        }
        */

        // get player to jump
        if ( (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) && _isGrounded)
        {
            _isGrounded = false;
           // Debug.Log("isNotGrounded");
            _rigidbody.linearVelocity = new Vector2
            (
                _rigidbody.linearVelocity.x,
                _jump
            );
            //_SpriteRenderer.sprite = jumpSprite;
            _animator.SetBool("inAir", true);
        }
        else 
        {
            _animator.SetBool("inAir", false);
        }

        // flip player directon
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _SpriteRenderer.flipX = true;
            _facingLeft = true;
            
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _SpriteRenderer.flipX = false;
            _facingLeft = false;
            
        }

        kickingTimer -= Time.deltaTime;
        _kickTime -= Time.deltaTime;
        if (Input.GetKey(KeyCode.Space) && _kickTime <= 0.0f)
        {
            Kick();
        }
        else 
        {
            kick = false;
        }
  
        if (_facingLeft == true && kick == false)
        {
          //  Debug.Log("unKickLeft");
            _kickLeft.gameObject.SetActive(false);
        }

        if (_facingLeft == false && kick == false)
        {
           // Debug.Log("unKickRight");
            _kickRight.gameObject.SetActive(false);
        }
    }



    // ------------------------------------------------------------------------
    private void Kick()
    {
       
        kick = true;
        // Set animation parameter.
        //_animator.SetBool("walking", _rigidbody.linearVelocity.x != 0.0f);
        _animator.SetBool("inAir", _rigidbody.linearVelocity.y != 0.0f);


        // Either activate left or right kick based on character facing
        kickingTimer = _kickCooldown;
        _animator.SetTrigger("kick");

        if (_facingLeft)
        {
            Debug.Log("kickedLeft");
            _kickLeft.SetActive(true); // activate kicksphere left


        }
        else
        {
            Debug.Log("kickedRight");
            _kickRight.SetActive(true); // activate kicksphere right

        }

        _lifetimeSeconds -= Time.deltaTime;

        if (_lifetimeSeconds == 0)
        {
            _kickRight.SetActive(false);
            _kickLeft.SetActive(false);
        }



    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("isGrounded");
        _isGrounded = true;
        


    }

}
