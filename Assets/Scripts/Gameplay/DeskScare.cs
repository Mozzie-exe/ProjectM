using UnityEngine;

// Çalışma odası: oyuncu içerideyken masadaki gaz lambası yanıp söner. Masaya yaklaşınca çekmece bir anda fırlayıp
// açılır (günlük sayfası içinde), lamba da sabit yanmaya başlar. Kurulum: Tools > Level > Build Desk Scare.
public class DeskScare : MonoBehaviour, ISaveState
{
    public Bounds room;
    public Light lamp;
    public HeadlightGlare glare;
    public AudioClip flutter;            // lamba her karardığında, kısık
    [Range(0f, 1f)] public float flutterVolume = 0.5f;

    public Drawer drawer;
    public Transform drawerFront;
    public AudioClip burst;
    [Range(0f, 1f)] public float burstVolume = 1f;

    public bool Fired { get; private set; }

    float lampIntensity, enteredAt = -1f;
    Color glareColor;
    bool lit;
    readonly PlayerView view = new PlayerView();

    void Awake()
    {
        if (lamp != null) lampIntensity = lamp.intensity;
        if (glare != null) glareColor = glare.color;
        SetLamp(0f);
    }

    void Update()
    {
        if (Fired) { SetLamp(Flame()); return; }
        if (!view.Refresh() || !room.Contains(view.Position))
        {
            enteredAt = -1f;
            SetLamp(0f);
            return;
        }
        if (enteredAt < 0f) enteredAt = Time.time;

        // Çekmeceyi oyuncu uzaktan kendisi açtıysa olay geçmiştir
        if (drawer.IsOpen) { Fired = true; return; }
        Vector3 p = drawerFront.position;
        if (DeskMath.Bursts(view.FlatDistance(p), view.Sees(p)))
        {
            Fired = true;
            drawer.Burst(burst, burstVolume);
            return;
        }

        bool was = lit;
        SetLamp(DeskMath.LampOn(Time.time - enteredAt) ? Flame() : 0f);
        if (was && !lit) GameAudio.PlayAt(flutter, lamp.transform.position, flutterVolume, AudioChannel.SFX, 30f, 4f);
    }

    public string SaveState() => Fired ? "1" : null;
    public void LoadState(string state) => Fired = true;

    static float Flame() => 1f - 0.25f * Mathf.PerlinNoise(Time.time * 2f, 0.5f);

    void SetLamp(float k)
    {
        lit = k > 0f;
        if (lamp != null)
        {
            lamp.intensity = lampIntensity * k;
            lamp.enabled = lit;
        }
        if (glare == null) return;
        glare.color = glareColor * k;
        glare.gameObject.SetActive(lit);
    }
}
