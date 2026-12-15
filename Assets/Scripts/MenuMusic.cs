using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMusic : MonoBehaviour
{
    private static MenuMusic _instance;

    [SerializeField] private AK.Wwise.Event menuAmbience;
    [SerializeField] private string[] menuScenes; // scenes where it keeps playing

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject); // the music is already playing
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (_instance == this)
            menuAmbience.Post(gameObject);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (System.Array.IndexOf(menuScenes, scene.name) >= 0) return;

        menuAmbience.Stop(gameObject);
        _instance = null;
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}