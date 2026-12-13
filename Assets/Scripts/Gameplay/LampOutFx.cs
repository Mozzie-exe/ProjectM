using UnityEngine;

// Gaz lambası sönerken: titrerken alev çırpınması, sönünce "püf" sesi, fitilde soğuyan kor ve ince duman. LanternTrail ile
// RoadScare çağırır, gerisini kendi yürütür (iz bitince de yarıda kalmaz). Kurulum: GasLampBuilder.OutFx.
public class LampOutFx : MonoBehaviour
{
    public ParticleSystem smoke;
    public Renderer ember;
    public HeadlightGlare emberGlare;    // kor uzaktan da okunsun
    public AudioClip flutter;            // titreme başlarken
    public AudioClip puff;               // söndüğü an
    [Range(0f, 1f)] public float volume = 0.8f;
    public float hearDistance = 45f;

    float at = -1f;
    Color glareColor;

    void Awake()
    {
        if (emberGlare != null) glareColor = emberGlare.color;
        Ember(0f);
    }

    public void Flutter() => Sound(flutter);

    void Sound(AudioClip c) => GameAudio.PlayAt(c, transform.position, volume, AudioChannel.SFX, hearDistance, hearDistance / 9f);

    public void Play()
    {
        at = Time.time;
        if (smoke != null) smoke.Play();
        Sound(puff);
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
}
