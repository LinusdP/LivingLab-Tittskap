using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Restart : MonoBehaviour {

    public void RestartApp() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // loads current scene
    }

}