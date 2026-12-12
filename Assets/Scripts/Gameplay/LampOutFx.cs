using UnityEngine;

// Gaz lambası sönerken: "püf" sesi, fitilde soğuyan kor, yükselen ince duman. LanternTrail çağırır, gerisini kendi yürütür
// (iz bitince de yarıda kalmaz). Kurulum: LanternTrailBuilder.
public class LampOutFx : MonoBehaviour
{
    public ParticleSystem smoke;
    public Renderer ember;
    public HeadlightGlare emberGlare;    // kor uzaktan da okunsun
    public AudioClip puff;               // boşsa kodla üretilir
    [Range(0f, 1f)] public float volume = 0.8f;

    static AudioClip synth;
    float at = -1f;
    Color glareColor;

    void Awake()
    {
        if (emberGlare != null) glareColor = emberGlare.color;
        Ember(0f);
    }

    public void Play()
    {
        at = Time.time;
        if (smoke != null) smoke.Play();
        if (puff == null && synth == null) synth = Synth();
        GameAudio.PlayAt(puff != null ? puff : synth, transform.position, volume, AudioChannel.SFX, 45f, 5f);
        Ember(1f);
    }

    void Update()
    {
        if (at < 0f) return;
        float k = TrailMath.EmberGain(Time.time - at);
        Ember(k);
        if (k <= 0f) at = -1f;
    }

    void Ember(float k)
    {
        if (ember != null)
        {
            ember.enabled = k > 0f;
            ember.transform.localScale = Vector3.one * (0.045f * Mathf.Sqrt(k));
        }
        if (emberGlare == null) return;
        emberGlare.color = glareColor * k;
        emberGlare.gameObject.SetActive(k > 0f);
    }

    // Kısa bir üfleme (boğuk gürültü) ve arkasından sönen ince tıslama
    public static AudioClip Synth()
    {
        const int rate = 44100;
        var d = new float[(int)(rate * 0.9f)];
        var rnd = new System.Random(7);
        float low = 0f, low2 = 0f, hiss = 0f, peak = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / rate, n = (float)(rnd.NextDouble() * 2.0 - 1.0);
            float cut = Mathf.Lerp(0.12f, 0.03f, t / 0.25f);      // üfleme gittikçe boğuklaşır
            low += (n - low) * cut;
            low2 += (low - low2) * cut;
            hiss += (n - hiss) * 0.5f;
            float blow = Mathf.Clamp01(t / 0.015f) * Mathf.Exp(-t * 14f);
            float tail = Mathf.Clamp01((t - 0.05f) / 0.05f) * Mathf.Exp(-t * 6f) * Mathf.Clamp01((0.9f - t) / 0.1f);
            d[i] = low2 * blow * 5f + (n - hiss) * tail * 0.12f;
            peak = Mathf.Max(peak, Mathf.Abs(d[i]));
        }
        for (int i = 0; i < d.Length; i++) d[i] *= 0.8f / peak;
        var c = AudioClip.Create("Lamba_Sonme", d.Length, 1, rate, false);
        c.SetData(d, 0);
        return c;
    }
}
