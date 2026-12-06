using UnityEngine;

// Add an enum to represent an item's rarity.

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private Player _player;
    [SerializeField] private float _inertia = 1.0f;
    // Add a member variable to represent this item's rarity.
    ///[SerializeField] private enum _rarity
    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void OnCollisionEnter2D(Collider force)
    {
        // Set the 'was kicked' flag.



        if (force.gameObject.tag.Equals("LeftKick"))
         {
             // Add the input force to the rigidbody to make the item fly.
             _rigidbody.AddForce(new Vector2(-1, 1) * _inertia, ForceMode2D.Impulse);
             ///_player.IncreasePoints();
         }
         else if (force.gameObject.tag.Equals("RightKick"))
         {
             _rigidbody.AddForce(new Vector2(1, 1) * _inertia, ForceMode2D.Impulse);
            /// _player.IncreasePoints();
         } 

        // Let the GameController know this object was kicked.

    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.

        // Destroy this item.
    }
}
