using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameLEvelManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReloadLevel()
    {
        StartCoroutine(ReloadRoutine());
    }

   
    IEnumerator ReloadRoutine()
    {
        yield return new WaitForSeconds(2F);
        int CurrentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentSceneIndex);
        Debug.Log("Reloading");
    }
}
