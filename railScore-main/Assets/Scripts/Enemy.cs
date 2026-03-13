using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject destroyedVFX;

    [SerializeField] int hitPoints = 4;
    [SerializeField] int scoreValue = 10;

    Scoreboard scoreboard; //We are not accessing scoreboard just defining...
    
    void Start()
    {
        //scoreboard = FindAnyObjectByType<Scoreboard>();
        scoreboard = GameObject.Find("ScoreBoard").GetComponent<Scoreboard>();
        //scoreboard = FindFirstObjectByType<Scoreboard>();
        //scoreboard = new Scoreboard();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //We are sending messages when an enemy gameobject collide our particles..This method is called
    //because we are interacting with our particle system's collider..
    void OnParticleCollision(GameObject other)
    {
        //Subtract hitPoints each time on particle collision
        hitPoints--;

        ProcessHit();

        //When an enemy collide with lasers we will instantiate/spawn destroy VFX..
        //There are so many ways to declare instantiate..Different overloads..
        
        //First Code Block
        #region
        //Instantiate(destroyedVFX, transform.position, Quaternion.identity);
        //Debug.Log("Enemy is Hit");
        //Destroy(this.gameObject);
        #endregion
    }

    private void ProcessHit()
    {
        if (hitPoints <= 0) //Instantiate particle effect
        {
            scoreboard.IncreaseScore(scoreValue);
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
            Debug.Log("Enemy is Hit");
            Destroy(this.gameObject);
        }

    }
}
