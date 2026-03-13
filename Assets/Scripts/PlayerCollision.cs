using UnityEngine;
using UnityEngine.UIElements;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] GameObject kabom; 

    GameLEvelManager gamelevelManager;
    void Start()
    {
        gamelevelManager = GameObject.Find("GameManager").GetComponent<GameLEvelManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        gamelevelManager.ReloadLevel();
        Debug.Log("Kamikaze gone but not forgotten " +other.name);
        Destroy(gameObject);
        Instantiate(kabom, transform.position, Quaternion.identity);
    }
}
