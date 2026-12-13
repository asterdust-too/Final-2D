using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity
{
    Common, Uncommon, Rare
}
public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private Player _player;
    [SerializeField] private float _inertia = 1.0f;
     private float _countdown = 1.0f;
    // Add a member variable to represent this item's rarity.
    public Rarity _itemRarity;
    public bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.

        _wasKicked = true;
        Debug.Log("_wasKicked");
             // Add the input force to the rigidbody to make the item fly.
             _rigidbody.AddForce(force * _inertia, ForceMode2D.Impulse);

        // Let the GameController know this object was kicked.
        _gameController.Kicked();
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {

        // If this object was kicked, explode.
        if (_wasKicked == true)
        {
            Explode();
        }
    }
    
    // ------------------------------------------------------------------------
    private void Explode()
    {
        string tag = gameObject.tag;

        if (tag.Equals("Kick"))
        {


            // Create the explosion VFX.
            GameObject explosion = Instantiate(_explosionVfxPrefab, gameObject.transform.position, Quaternion.identity);
            explosion.transform.position = gameObject.transform.position;
            explosion.gameObject.SetActive(true);
            // Destroy this item.
            gameObject.SetActive(false);
            return;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag.Equals("LeftKick"))
        {
            _wasKicked = true;
            _rigidbody.AddForce(new Vector2(-1, 1) * _inertia, ForceMode2D.Impulse);
            GameObject explosion = Instantiate(_explosionVfxPrefab, gameObject.transform.position, Quaternion.identity);
            explosion.transform.position = gameObject.transform.position;
            explosion.gameObject.SetActive(true);
            gameObject.SetActive(false);
            gameObject.tag = "Kick";
        }
        else if (other.gameObject.tag.Equals("RightKick"))
        {
            _wasKicked = true;
            _rigidbody.AddForce(new Vector2(1, 1) * _inertia, ForceMode2D.Impulse);
            GameObject explosion = Instantiate(_explosionVfxPrefab, gameObject.transform.position, Quaternion.identity);
            explosion.transform.position = gameObject.transform.position;
            explosion.gameObject.SetActive(true);
            gameObject.SetActive(false);
            gameObject.tag = "Kick";
        }
    }

}
