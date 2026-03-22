using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            // ถ้าอยู่ใน Unity Editor จะหยุด Play Mode
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            // ถ้าเป็น Build จริง จะปิดแอพ
            Application.Quit();
        #endif
        
        Debug.Log("Game Quit!");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
