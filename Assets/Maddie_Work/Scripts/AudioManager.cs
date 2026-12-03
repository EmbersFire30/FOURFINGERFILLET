using UnityEngine;

// One AudioManager is put in every scene. The first one survives scene changes and
// any extra copies delete themselves, so you can press Play in any scene and still hear sounds.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Xylophone notes - played when food is caught")]
    [SerializeField] private AudioClip[] catchNotes;
    [SerializeField, Range(0f, 1f)] private float catchVolume = 0.8f;

    [Header("Jenga blocks - played when hovering buttons and pie slices")]
    [SerializeField] private AudioClip[] hoverSounds;
    [SerializeField, Range(0f, 1f)] private float hoverVolume = 0.6f;

    [Header("Small random pitch change so repeats don't sound identical")]
    [SerializeField] private float pitchVariation = 0.05f;

    private AudioSource source;
    private int lastCatch = -1;
    private int lastHover = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }
        source.playOnAwake = false;
    }

    public static void PlayCatch()
    {
        if (Instance != null)
        {
            Instance.PlayRandom(Instance.catchNotes, ref Instance.lastCatch, Instance.catchVolume);
        }
    }

    public static void PlayHover()
    {
        if (Instance != null)
        {
            Instance.PlayRandom(Instance.hoverSounds, ref Instance.lastHover, Instance.hoverVolume);
        }
    }

    // Picks a random clip, never the same one twice in a row
    private void PlayRandom(AudioClip[] clips, ref int last, float volume)
    {
        if (clips == null || clips.Length == 0)
        {
            return;
        }

        int index = Random.Range(0, clips.Length);
        if (clips.Length > 1 && index == last)
        {
            index = (index + Random.Range(1, clips.Length)) % clips.Length;
        }
        last = index;

        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        source.PlayOneShot(clips[index], volume);
    }
}
