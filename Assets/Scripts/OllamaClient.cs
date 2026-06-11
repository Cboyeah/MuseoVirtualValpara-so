using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class OllamaRequest
{
    public string model;
    public string prompt;
    public bool stream;
}

[System.Serializable]
public class OllamaResponse
{
    public string response;
}

public class OllamaClient : MonoBehaviour
{
    private const string URL = "http://localhost:11434/api/generate";

    [Header("Modelo local de Ollama")]
    public string modelName = "qwen2.5:14b";

    [Header("Mensaje cuando Ollama no está disponible")]
    [TextArea(2, 4)]
    public string mensajeSinConexion = "El LLM local no está conectado en este momento. Activa Ollama para poder generar respuestas del guía inteligente.";

    public IEnumerator GenerarRespuesta(string prompt, System.Action<string> callback)
    {
        OllamaRequest request = new OllamaRequest
        {
            model = modelName,
            prompt = prompt,
            stream = false
        };

        string json = JsonUtility.ToJson(request);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest www = new UnityWebRequest(URL, "POST");
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");
        www.timeout = 15;

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(www.downloadHandler.text);

            if (response != null && !string.IsNullOrEmpty(response.response))
            {
                callback(response.response.Trim());
            }
            else
            {
                callback("No recibí una respuesta válida del modelo local.");
            }
        }
        else
        {
            callback(mensajeSinConexion);
        }

        www.Dispose();
    }
}