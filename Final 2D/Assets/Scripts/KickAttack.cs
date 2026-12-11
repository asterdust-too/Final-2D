using System.Threading;
using UnityEngine;


public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;
    public bool _wasKicked;
    // Add a member variable to represent the timer.
    private Timer explosionTime;
    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _lifetime -= Time.deltaTime;

    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out
    private void Update()
    {
        if (_lifetime <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Kickable>())
        {
            Debug.Log("circle kicked item");
            _wasKicked = true;
            
        }

    }

    
}