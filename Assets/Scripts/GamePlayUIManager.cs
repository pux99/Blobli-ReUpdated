using System;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utilities;

public class GamePlayUIManager : MonoBehaviour
{
    public UiInventory Inventory;
    public PauseMenu PauseMenu;
    void Awake()
    {
        Inventory.Start(this);
        PauseMenu.Setup();
    }

    public void ToggelPauseMenu()
    {
        PauseMenu.pauseMenu.SetActive(!PauseMenu.pauseMenu.activeInHierarchy);
    }
}
[Serializable]
public class PauseMenu
{
    public GameObject pauseMenu;
    public Button resume;
    public Button reset;
    public Button maimMenu;
    public int menuLevel;

    public void Setup()
    {
        resume.onClick.AddListener(TurnOff);
        reset.onClick.AddListener(ResetLevel);
        maimMenu.onClick.AddListener(GoToMainMenu);
    }

    public void ResetLevel()
    {
        StopAmbience();
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    private void GoToMainMenu()
    {
        StopAmbience();
        SceneManager.LoadScene(menuLevel);
    }

    private void StopAmbience()
    {
        ServiceLocator.Instance.GetService<GameManager>().KillAmbience();
    }
    private void TurnOff()
    {
        pauseMenu.SetActive(false);
    }
}
