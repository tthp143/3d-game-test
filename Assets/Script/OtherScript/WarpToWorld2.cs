using UnityEngine;
using UnityEngine.SceneManagement;

public class WarpToWorld2 : MonoBehaviour
{
    public int lvlToLoad;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("hero"))
        {
            SceneManager.LoadScene(lvlToLoad);   
        }
    }
}
