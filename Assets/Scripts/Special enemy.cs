//using System.Collections;
//using Unity.VisualScripting;
//using UnityEngine;

//public class Specialenemy : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    [SerializeField] GameObject destroyedVFX;

//    [SerializeField] int hitPoints = 4;
//    [SerializeField] int scoreValue = 10;
//    [SerializeField] bool won = false;
//    private float wfs = 3;

//    Scoreboard scoreboard; //We are not accessing scoreboard just defining...

//    void Start()
//    {
//        //scoreboard = FindAnyObjectByType<Scoreboard>();
//        scoreboard = GameObject.Find("ScoreBoard").GetComponent<Scoreboard>();
//        //scoreboard = FindFirstObjectByType<Scoreboard>();
//        //scoreboard = new Scoreboard();
//    }

//    // Update is called once per frame


//    //We are sending messages when an enemy gameobject collide our particles..This method is called
//    //because we are interacting with our particle system's collider..
//    void OnParticleCollision(GameObject other)
//    {
//        //Subtract hitPoints each time on particle collision
//        hitPoints--;

//        ProcessHit();

//        //When an enemy collide with lasers we will instantiate/spawn destroy VFX..
//        //There are so many ways to declare instantiate..Different overloads..

//        //First Code Block
//        #region
//        //Instantiate(destroyedVFX, transform.position, Quaternion.identity);
//        //Debug.Log("Enemy is Hit");
//        //Destroy(this.gameObject);
//        #endregion
//    }

//    //IEnumerator endtime()
//    //{
//    //    yield return new WaitForSeconds(3f);
//    //    Debug.Log("game ends in 3 seconds");        
//    //    Time.timeScale = 0f; 
//    //    Application.Quit();

//    //}


//    //private void ProcessHit()
//    //{
//    //    if (hitPoints <= 0) //Instantiate particle effect
//    //    {
//    //        scoreboard.IncreaseScore(scoreValue);
//    //        Instantiate(destroyedVFX, transform.position, Quaternion.identity);
//    //        Debug.Log("Enemy is Hit");
//    //        StartCoroutine(endtime());
//    //        Destroy(this.gameObject);


//    //    }

//    //}


//    private void ProcessHit()
//    {
//        if (hitPoints <= 0)
//        {
//            scoreboard.IncreaseScore(scoreValue);
//            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
//            Debug.Log("Enemy is Hit");

//            // 1. Disable the visuals and physics so the enemy "disappears"
//            GetComponent<Renderer>().enabled = false;
//            GetComponent<Collider>().enabled = false;

//            // 2. Start the coroutine (the object is still alive to run it)
//            StartCoroutine(endtime());
//        }
//    }

//    IEnumerator endtime()
//    {
//        Debug.Log("Timer started: game ends in 3 seconds");
//        yield return new WaitForSeconds(3f);

//        Time.timeScale = 0f;

//        // 3. Destroy the object now that the timer is done
//        Destroy(this.gameObject);

//        // Note: Application.Quit() is ignored inside the Unity Editor.
//        // We can add a check to make it stop playing in the Editor too!
//#if UNITY_EDITOR
//        UnityEditor.EditorApplication.isPlaying = false;
//#else
//    Application.Quit();
//#endif
//    }




//}

using System.Collections;
using UnityEngine;

public class Specialenemy : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;
    [SerializeField] int hitPoints = 4;
    [SerializeField] int scoreValue = 10;

    Scoreboard scoreboard;

    // 1. Add this flag to check if the enemy is already dead
    private bool isDead = false;

    void Start()
    {
        scoreboard = GameObject.Find("ScoreBoard").GetComponent<Scoreboard>();
    }

    void OnParticleCollision(GameObject other)
    {
        // 2. If the enemy is already dead, stop right here. Ignore further hits.
        if (isDead) { return; }

        hitPoints--;
        ProcessHit();
    }

    private void ProcessHit()
    {
        if (hitPoints <= 0 && !isDead)
        {
            isDead = true;

            scoreboard.IncreaseScore(scoreValue);
            Instantiate(destroyedVFX, transform.position, Quaternion.identity);
            Debug.Log("Enemy is dead. Starting 3-second countdown.");

            // 1. Hide the enemy (Checks parent AND all child objects)
            Renderer[] allRenderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in allRenderers)
            {
                r.enabled = false;
            }

            // 2. Disable the colliders (Also good to check children just in case!)
            Collider[] allColliders = GetComponentsInChildren<Collider>();
            foreach (Collider c in allColliders)
            {
                c.enabled = false;
            }

            // 3. Cut the Timeline strings by disabling the Animator
            Animator myAnimator = GetComponent<Animator>();
            if (myAnimator != null)
            {
                myAnimator.enabled = false;
            }

            // Start the timer
            StartCoroutine(endtime());
        }
    }

    IEnumerator endtime()
    {
        // Use realtime just in case Time.timeScale was altered elsewhere
        yield return new WaitForSecondsRealtime(3f);

        Debug.Log("Game Over!");
        Time.timeScale = 0f;

        // This will successfully quit whether you are in the Editor or a built game
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif

        // Finally destroy the leftover invisible object
        Destroy(this.gameObject);
    }
}
