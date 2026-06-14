using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class OllamaRequest
{
    public string model;
    public string system;
    public string prompt;
    public bool stream;
    public bool think;
    public string keep_alive;
    public OllamaGenerationOptions options;
}

[System.Serializable]
public class OllamaGenerationOptions
{
    public int num_ctx;
    public int num_predict;
    public float temperature;
    public float top_p;
    public int top_k;
}

[System.Serializable]
public class OllamaResponse
{
    public string response;
    public string error;
    public long total_duration;
    public long load_duration;
    public int prompt_eval_count;
    public long prompt_eval_duration;
    public int eval_count;
    public long eval_duration;
}

[System.Serializable]
public class OllamaModelInfo
{
    public string name;
    public string model;
}

[System.Serializable]
public class OllamaModelsResponse
{
    public OllamaModelInfo[] models;
}

public class OllamaClient : MonoBehaviour
{
    [Header("Servidor local de Ollama")]
    public string ollamaBaseUrl = "http://127.0.0.1:11434";
    public int requestTimeoutSeconds = 90;

    [Header("Modelo local de Ollama")]
    public string modelName = "qwen3.5:9b";
    public string fallbackModelName = "qwen3.5:9b";

    [Header("Rendimiento")]
    [Range(1024, 8192)]
    public int contextWindow = 4096;

    [Range(32, 512)]
    public int maxOutputTokens = 128;

    [Range(0f, 1f)]
    public float temperature = 0.35f;

    public bool enableThinking = false;
    public string keepAlive = "1m";

    [Header("Mensaje cuando Ollama no esta disponible")]
    [TextArea(2, 4)]
    public string mensajeSinConexion = "El LLM local no esta conectado en este momento. Activa Ollama para poder generar respuestas del guia inteligente.";

    public IEnumerator GenerarRespuesta(string systemPrompt, string prompt, System.Action<string> callback)
    {
        string selectedModel = modelName;
        yield return StartCoroutine(ResolverModeloDisponible(modelName, fallbackModelName, resolvedModel =>
        {
            selectedModel = resolvedModel;
        }));

        if (string.IsNullOrWhiteSpace(selectedModel))
        {
            callback("Ollama esta activo, pero no encontre modelos instalados para responder. Revisa `ollama list`.");
            yield break;
        }

        OllamaRequest request = new OllamaRequest
        {
            model = selectedModel,
            system = systemPrompt,
            prompt = prompt,
            stream = false,
            think = enableThinking,
            keep_alive = string.IsNullOrWhiteSpace(keepAlive) ? "1m" : keepAlive.Trim(),
            options = new OllamaGenerationOptions
            {
                num_ctx = Mathf.Clamp(contextWindow, 1024, 8192),
                num_predict = Mathf.Clamp(maxOutputTokens, 32, 512),
                temperature = Mathf.Clamp01(temperature),
                top_p = 0.9f,
                top_k = 20
            }
        };

        string json = JsonUtility.ToJson(request);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest www = new UnityWebRequest(BuildUrl("/api/generate"), "POST");
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");
        www.timeout = Mathf.Max(15, requestTimeoutSeconds);

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(www.downloadHandler.text);

            if (response != null && !string.IsNullOrEmpty(response.error))
            {
                Debug.LogWarning("Ollama devolvio error: " + response.error);
                callback("Ollama respondio con un error del modelo: " + response.error);
            }
            else if (response != null && !string.IsNullOrEmpty(response.response))
            {
                LogPerformance(response, selectedModel);
                callback(response.response.Trim());
            }
            else
            {
                Debug.LogWarning("Respuesta vacia o inesperada de Ollama: " + www.downloadHandler.text);
                callback("No recibi una respuesta valida del modelo local.");
            }
        }
        else
        {
            Debug.LogWarning("No se pudo conectar con Ollama. URL: " + BuildUrl("/api/generate") + " Resultado: " + www.result + " HTTP: " + www.responseCode + " Error: " + www.error);
            callback(BuildConnectionMessage(www));
        }

        www.Dispose();
    }

    private static void LogPerformance(OllamaResponse response, string selectedModel)
    {
        double totalSeconds = response.total_duration / 1_000_000_000d;
        double loadSeconds = response.load_duration / 1_000_000_000d;
        double promptSeconds = response.prompt_eval_duration / 1_000_000_000d;
        double generationSeconds = response.eval_duration / 1_000_000_000d;
        double tokensPerSecond = generationSeconds > 0d ? response.eval_count / generationSeconds : 0d;

        Debug.Log(
            "Ollama `" + selectedModel + "`: " +
            totalSeconds.ToString("F2") + " s total, " +
            loadSeconds.ToString("F2") + " s carga, " +
            promptSeconds.ToString("F2") + " s prompt (" + response.prompt_eval_count + " tokens), " +
            generationSeconds.ToString("F2") + " s respuesta (" + response.eval_count + " tokens, " +
            tokensPerSecond.ToString("F1") + " tok/s)."
        );
    }

    private IEnumerator ResolverModeloDisponible(string preferredModel, string fallbackModel, System.Action<string> callback)
    {
        UnityWebRequest www = UnityWebRequest.Get(BuildUrl("/api/tags"));
        www.timeout = 5;

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning("No se pudo consultar /api/tags de Ollama. Se intentara usar el modelo configurado. Error: " + www.error);
            callback(preferredModel);
            www.Dispose();
            yield break;
        }

        OllamaModelsResponse tags = JsonUtility.FromJson<OllamaModelsResponse>(www.downloadHandler.text);
        List<string> availableModels = new List<string>();
        if (tags != null && tags.models != null)
        {
            foreach (OllamaModelInfo info in tags.models)
            {
                if (info == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(info.name))
                {
                    availableModels.Add(info.name);
                }

                if (!string.IsNullOrWhiteSpace(info.model) && !availableModels.Contains(info.model))
                {
                    availableModels.Add(info.model);
                }
            }
        }

        if (availableModels.Contains(preferredModel))
        {
            callback(preferredModel);
        }
        else if (availableModels.Contains(fallbackModel))
        {
            Debug.LogWarning("El modelo configurado `" + preferredModel + "` no aparece en Ollama. Usando fallback `" + fallbackModel + "`.");
            callback(fallbackModel);
        }
        else if (availableModels.Count > 0)
        {
            Debug.LogWarning("Ni `" + preferredModel + "` ni `" + fallbackModel + "` aparecen en Ollama. Usando `" + availableModels[0] + "`.");
            callback(availableModels[0]);
        }
        else
        {
            callback(null);
        }

        www.Dispose();
    }

    private string BuildUrl(string path)
    {
        string baseUrl = string.IsNullOrWhiteSpace(ollamaBaseUrl) ? "http://127.0.0.1:11434" : ollamaBaseUrl.Trim();
        return baseUrl.TrimEnd('/') + path;
    }

    private string BuildConnectionMessage(UnityWebRequest request)
    {
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            return mensajeSinConexion + "\n\nDetalle: no se pudo conectar a " + BuildUrl("/api/generate") + ". Prueba reiniciar Ollama o revisar la URL del servidor.";
        }

        if (request.result == UnityWebRequest.Result.DataProcessingError)
        {
            return "Ollama respondio, pero Unity no pudo procesar la respuesta. Detalle: " + request.error;
        }

        if (request.result == UnityWebRequest.Result.ProtocolError)
        {
            return "Ollama respondio con HTTP " + request.responseCode + ". Detalle: " + request.downloadHandler.text;
        }

        return mensajeSinConexion + "\n\nDetalle: " + request.error;
    }
}
