using UnityEngine;
using UnityEngine.SceneManagement;

public class MuseumAudioFeedback : MonoBehaviour
{
    private static MuseumAudioFeedback instance;

    private AudioSource footstepsSource;
    private AudioSource interactionSource;
    private AudioClip footstepClip;
    private AudioClip interactionClip;

    private CharacterController playerController;
    private float nextStepTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }

        GameObject audioObject = new GameObject("MuseumAudioFeedback");
        instance = audioObject.AddComponent<MuseumAudioFeedback>();
        DontDestroyOnLoad(audioObject);
    }

    public static void PlayInteraction()
    {
        EnsureInstance();

        if (instance.interactionSource != null && instance.interactionClip != null)
        {
            instance.interactionSource.PlayOneShot(instance.interactionClip, 0.42f);
        }
    }

    private static void EnsureInstance()
    {
        if (instance == null)
        {
            Bootstrap();
        }
    }

    private void Awake()
    {
        footstepsSource = gameObject.AddComponent<AudioSource>();
        footstepsSource.playOnAwake = false;
        footstepsSource.spatialBlend = 0f;
        footstepsSource.volume = 0.18f;

        interactionSource = gameObject.AddComponent<AudioSource>();
        interactionSource.playOnAwake = false;
        interactionSource.spatialBlend = 0f;
        interactionSource.volume = 0.45f;

        footstepClip = CreateFootstepClip();
        interactionClip = CreateInteractionClip();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        FindPlayerController();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindPlayerController();
    }

    private void Update()
    {
        if (playerController == null)
        {
            FindPlayerController();
            return;
        }

        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        bool hasInput = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.05f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.05f;
        bool grounded = !playerController.enabled || playerController.isGrounded;

        if (cursorLocked && hasInput && grounded && Time.time >= nextStepTime)
        {
            footstepsSource.pitch = Random.Range(0.92f, 1.08f);
            footstepsSource.PlayOneShot(footstepClip, 0.55f);
            nextStepTime = Time.time + 0.42f;
        }
    }

    private void FindPlayerController()
    {
        GameObject player = GameObject.Find("Player");
        playerController = player != null ? player.GetComponent<CharacterController>() : FindAnyObjectByType<CharacterController>();
    }

    private AudioClip CreateFootstepClip()
    {
        const int sampleRate = 44100;
        int samples = Mathf.RoundToInt(sampleRate * 0.16f);
        float[] data = new float[samples];
        System.Random random = new System.Random(144);

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Exp(-t * 18f);
            float lowTap = Mathf.Sin(2f * Mathf.PI * 95f * t) * 0.35f;
            float grain = ((float)random.NextDouble() * 2f - 1f) * 0.18f;
            data[i] = (lowTap + grain) * envelope;
        }

        AudioClip clip = AudioClip.Create("SFX_Paso_Museo", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioClip CreateInteractionClip()
    {
        const int sampleRate = 44100;
        int samples = Mathf.RoundToInt(sampleRate * 0.22f);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = Mathf.Exp(-t * 14f);
            float chime = Mathf.Sin(2f * Mathf.PI * 740f * t) * 0.22f;
            float body = Mathf.Sin(2f * Mathf.PI * 370f * t) * 0.12f;
            data[i] = (chime + body) * envelope;
        }

        AudioClip clip = AudioClip.Create("SFX_Interaccion_Museo", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
