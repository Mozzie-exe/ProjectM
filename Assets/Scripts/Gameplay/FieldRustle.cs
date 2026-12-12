using UnityEngine;

// Fotoğraftan sonra tarlada: oyuncu yürürken arkasında ve yanında mısır hışırtısı onunla ilerler, durunca biraz
// gecikerek o da durur. Ne zaman çalacağı RustleGate'te. Kurulum: Tools > Level > Build Scarecrow Watch.
public class FieldRustle : MonoBehaviour
{
    public Vector3 areaMin, areaMax;     // tarla (dünya)
    public AudioClip rustle;
    [Range(0f, 1f)] public float volume = 0.55f;

    const float Side = 8f, Behind = 5f, FadeIn = 0.3f, FadeOut = 0.2f, Follow = 3f;

    public bool Playing { get; private set; }

    readonly RustleGate gate = new RustleGate();
    PlayerMovement player;
    AudioSource src;
    float side = 1f;
    Vector3 heading = Vector3.forward, lastPos;

    void Update()
    {
        if (player == null)
        {
            if (PlayerInventory.Instance != null) player = PlayerInventory.Instance.GetComponentInParent<PlayerMovement>();
            if (player == null) return;
            lastPos = player.transform.position;
        }
        Vector3 p = player.transform.position;
        Vector3 step = p - lastPos; step.y = 0f;
        lastPos = p;
        bool active = player.isActiveAndEnabled;
        if (active && step.sqrMagnitude > 1e-6f) heading = step.normalized;

        bool inField = p.x > areaMin.x && p.x < areaMax.x && p.z > areaMin.z && p.z < areaMax.z;
        bool allowed = active && inField && Progress.Has(ItemIds.CluePhoto) && !Progress.Has(ItemIds.KeyBasement);
        bool was = Playing;
        Playing = gate.Tick(Time.deltaTime, allowed, active && player.IsMoving);

        if (Playing && !was) side = Random.value < 0.5f ? -1f : 1f;
        Vector3 target = p + new Vector3(heading.z, 0f, -heading.x) * (side * Side) - heading * Behind;
        if (Playing && src == null)
        {
            if (rustle == null) return;
            src = new GameObject("TarlaHisirti").AddComponent<AudioSource>();
            src.transform.SetParent(transform, false);
            src.clip = rustle;
            src.loop = true;
            src.playOnAwake = false;
            src.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
            GameAudio.Apply3D(src, 4f, 35f);
            src.volume = 0f;
        }
        if (src == null) return;
        if (Playing && !src.isPlaying) { src.transform.position = target; src.time = Random.Range(0f, rustle.length * 0.8f); src.Play(); }
        if (!src.isPlaying) return;
        // Oyuncu dönünce ses de birden yan değiştirmesin, arkasından dolansın
        src.transform.position = Vector3.Lerp(src.transform.position, target, 1f - Mathf.Exp(-Follow * Time.deltaTime));
        src.volume = Mathf.MoveTowards(src.volume, Playing ? volume : 0f, volume / (Playing ? FadeIn : FadeOut) * Time.deltaTime);
        if (!Playing && src.volume <= 0f) src.Stop();
    }
}
