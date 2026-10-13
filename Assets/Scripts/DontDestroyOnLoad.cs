using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DontKillMe : MonoBehaviour
{
    [SerializeField] private string[] sceneNames; // Name of scene to destroy object when reached

    private void Awake()
    {    
        DontKillMe[] numOfScripts = FindObjectsByType<DontKillMe>(sortMode: FindObjectsSortMode.None);
        List<GameObject> objectsWithSameName = new List<GameObject>();

        foreach (DontKillMe script in numOfScripts)
        {
            if(script.transform.gameObject.name == gameObject.name)
            {
                objectsWithSameName.Add(script.gameObject);
            }
        }
   
        int numOfInstances = objectsWithSameName.Count;

        if (numOfInstances > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        if(sceneNames.Length > 0)
        {
            StartCoroutine(CheckScene(sceneNames));
        }
    }

    IEnumerator CheckScene(string[] scenes)
    {
        while (true)
        {
            for(int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i] == SceneManager.GetActiveScene().name)
                {
                    Destroy(this.gameObject);
                }
            }

            yield return new WaitForSecondsRealtime(2f);
        }
    }

}
