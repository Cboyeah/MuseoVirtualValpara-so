using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class GameScreenshotCapture : MonoBehaviour
{
    private static GameScreenshotCapture instance;

    [Header("Captura de pantalla")]
    public KeyCode mainKey = KeyCode.P;
    public KeyCode keypadKey = KeyCode.KeypadPlus;
    public int superSize = 1;
    public string outputDirectory = @"C:\Users\sebaf\Desktop\imagenes";

    private bool captureInProgress;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }

        GameObject captureObject = new GameObject("GameScreenshotCapture");
        instance = captureObject.AddComponent<GameScreenshotCapture>();
        DontDestroyOnLoad(captureObject);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Update()
    {
        if (captureInProgress)
        {
            return;
        }

        if (Input.GetKeyDown(mainKey) || Input.GetKeyDown(keypadKey) || Input.GetKeyDown(KeyCode.Equals))
        {
            StartCoroutine(CaptureGameView());
        }
    }

    private IEnumerator CaptureGameView()
    {
        captureInProgress = true;
        yield return new WaitForEndOfFrame();

        string directory = string.IsNullOrWhiteSpace(outputDirectory)
            ? Path.Combine(Application.persistentDataPath, "Screenshots")
            : outputDirectory;
        Directory.CreateDirectory(directory);

        string fileName = "MuseoVirtual_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
        string path = Path.Combine(directory, fileName);

        ScreenCapture.CaptureScreenshot(path, Mathf.Max(1, superSize));
        Debug.Log("Screenshot del juego guardada en: " + path);

        yield return null;
        captureInProgress = false;
    }
}
