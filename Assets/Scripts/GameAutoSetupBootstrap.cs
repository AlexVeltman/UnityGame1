using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameAutoSetupBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InstallBootstrapHooks()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureBootstrapExists();
    }

    private static void EnsureBootstrapExists()
    {
        if (Object.FindObjectOfType<GameAutoSetup2D>() != null)
        {
            return;
        }

        GameObject bootstrap = new GameObject("GameBootstrap_Auto");
        bootstrap.AddComponent<GameAutoSetup2D>();
    }
}
