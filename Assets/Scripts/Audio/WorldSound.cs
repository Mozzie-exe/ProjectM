using UnityEngine;

// Sahnede kalıcı duran 3D ses kaynağı (hayvan, çeşme...): AudioSource'un Min/Max mesafesini korur ama
// maxDistance'ta tamamen susar ve duvar arkasında (IndoorZone) boğuklaşır. Unity'nin logaritmik eğrisi
// sıfıra inmediği için bu bileşen olmadan ses haritanın her yerinden duyulur.
[RequireComponent(typeof(AudioSource))]
public class WorldSound : MonoBehaviour
{
    [Tooltip("Duvar arkasına geçince/çıkınca sesin değişme hızı (1/sn)")]
    public float occlusionSpeed = 3f;

    AudioSource src;
    AudioLowPassFilter lowPass;
    float baseVolume;
    float occlusion = -1f;   // -1: henüz ölçülmedi, ilk ölçüm anında uygulanır

    void Awake() => Setup();

    public void Setup()
    {
        if (src) return;
        src = GetComponent<AudioSource>();
        baseVolume = src.volume;
        GameAudio.Apply3D(src, src.minDistance, src.maxDistance);
        if (!TryGetComponent(out lowPass)) lowPass = gameObject.AddComponent<AudioLowPassFilter>();
        Apply(0f);
    }

    public void Apply(float occlusion01)
    {
        src.volume = baseVolume * GameAudio.OccludedGain(occlusion01);
        lowPass.cutoffFrequency = GameAudio.OccludedCutoff(occlusion01);
        lowPass.enabled = occlusion01 > 0f;
    }

    void Update()
    {
        if (!GameAudio.TryListener(out Vector3 lp)) return;
        Vector3 pos = transform.position;
        // Menzil dışında zaten sessiz; yeniden yaklaşınca ölçüm beklemeden uygulansın
        if ((lp - pos).sqrMagnitude > src.maxDistance * src.maxDistance) { occlusion = -1f; return; }
        float target = IndoorZone.Occlusion(lp, pos);
        float next = occlusion < 0f ? target : Mathf.MoveTowards(occlusion, target, occlusionSpeed * Time.deltaTime);
        if (next == occlusion) return;
        occlusion = next;
        Apply(occlusion);
    }
}
