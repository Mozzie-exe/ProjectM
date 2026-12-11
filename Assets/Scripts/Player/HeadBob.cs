using UnityEngine;

// Kamera tutucusuna (CamHolder) ya da kameraya eklenir.
// Yürürken kafayı yukarı-aşağı ve hafif sağa-sola sallar (8 çizer gibi).
public class HeadBob : MonoBehaviour
{
    [Header("Yürüme")]
    public float walkFrequency = 10f;   // adım hızı
    public float walkAmplitude = 0.05f; // dikey sallanma miktarı

    [Header("Koşma")]
    public float sprintFrequency = 15f;
    public float sprintAmplitude = 0.09f;

    [Header("Eğilme")]
    [Range(0f, 1f)] public float crouchAmplitudeMultiplier = 0.5f;
    [Range(0.1f, 1f)] public float crouchFrequencyMultiplier = 0.7f;

    [Header("Genel")]
    [Range(0f, 1f)] public float horizontalRatio = 0.5f; // yanal sallanma / dikey sallanma
    public float blendSpeed = 8f;  // başlama/durma yumuşaklığı
    public float returnSpeed = 6f; // dururken merkeze dönüş hızı
    [Tooltip("Ayarlar > Kafa sallanması (0-1). 0'da kamera sallanmaz, adım sesleri sürer.")]
    [Range(0f, 1f)] public float intensity = 1f;

    public PlayerMovement player;

    [Header("Adım sesi")]
    public AudioClip[] footsteps;          // boşsa Resources/Footsteps içindekiler kullanılır
    public AudioClip[] woodFootsteps;      // ev ve kulübe içi; boşsa Resources/Footsteps_Ev
    public float walkStepVolume = 0.55f;
    public float sprintStepVolume = 0.8f;
    public float crouchStepVolume = 0.25f;

    Vector3 startLocalPos;
    int lastStep = -1;
    float timer;
    float currentAmplitude;
    float currentFrequency;
    float lastGroundedTime;

    void Start()
    {
        startLocalPos = transform.localPosition;

        if (player == null)
            player = GetComponentInParent<PlayerMovement>();

        if (footsteps == null || footsteps.Length == 0)
            footsteps = Resources.LoadAll<AudioClip>("Footsteps");
        if (woodFootsteps == null || woodFootsteps.Length == 0)
            woodFootsteps = Resources.LoadAll<AudioClip>("Footsteps_Ev");
    }

    void Update()
    {
        // Zemin kontrolü yürürken bir anlık kesilirse sallanma durup başlamasın
        if (player == null || player.IsGrounded) lastGroundedTime = Time.time;
        bool groundedRecently = Time.time - lastGroundedTime < 0.2f;

        bool bobbing = player != null ? (player.IsMoving && groundedRecently) : IsMovingFallback();
        bool sprinting = player != null && player.IsSprinting;

        bool crouching = player != null && player.IsCrouching;

        float targetAmp = bobbing ? (sprinting ? sprintAmplitude : walkAmplitude) * intensity : 0f;
        float targetFreq = sprinting ? sprintFrequency : walkFrequency;

        if (crouching)
        {
            targetAmp *= crouchAmplitudeMultiplier;
            targetFreq *= crouchFrequencyMultiplier;
        }

        currentAmplitude = Mathf.Lerp(currentAmplitude, targetAmp, Time.deltaTime * blendSpeed);
        currentFrequency = Mathf.Lerp(currentFrequency, targetFreq, Time.deltaTime * blendSpeed);

        if (bobbing)
        {
            float prevTimer = timer;
            timer += Time.deltaTime * currentFrequency;

            // Kafa her adımın en alt noktasına (sin = -1) indiğinde ayak yere basar
            if (StepIndex(prevTimer) != StepIndex(timer))
                PlayFootstep(sprinting ? sprintStepVolume : crouching ? crouchStepVolume : walkStepVolume);

            // Dikey: her adımda bir iniş-çıkış. Yanal: iki adımda bir sağ-sol.
            float y = Mathf.Sin(timer) * currentAmplitude;
            float x = Mathf.Cos(timer * 0.5f) * currentAmplitude * horizontalRatio;

            transform.localPosition = startLocalPos + new Vector3(x, y, 0f);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, startLocalPos, Time.deltaTime * returnSpeed);

            // Tekrar yürümeye başlayınca sıçrama olmasın diye zamanlayıcıyı nötr noktaya getir
            if ((transform.localPosition - startLocalPos).sqrMagnitude < 0.00001f)
                timer = 0f;
        }
    }

    static int StepIndex(float t) => Mathf.FloorToInt((t - 1.5f * Mathf.PI) / (2f * Mathf.PI));

    void PlayFootstep(float volume)
    {
        Vector3 feet = player != null ? player.transform.position : transform.position;
        var set = OnWoodFloor(feet) && woodFootsteps != null && woodFootsteps.Length > 0 ? woodFootsteps : footsteps;
        if (set == null || set.Length == 0) return;
        int i = Random.Range(0, set.Length);
        if (set.Length > 1 && i == lastStep) i = (i + 1) % set.Length; // aynı klip arka arkaya çalmasın
        lastStep = i;
        GameAudio.PlayAt(set[i], feet, volume, AudioChannel.SFX, 20f, 1.5f, false, Random.Range(0.95f, 1.05f));
    }

    // shortcut: zemin bölge adından anlaşılıyor (ev, kulübe = ahşap); başka zemin türü eklenince IndoorZone'a alan koy
    static bool OnWoodFloor(Vector3 p)
    {
        var z = IndoorZone.At(p);   // bodrum evin içinde ama daha küçük, o yüzden bodrumda bot sesi kalır
        if (z == null || (z.name != "IndoorZone_Ev" && z.name != "IndoorZone_Kulube")) return false;
        // Bölge kutusu duvarlardan taşabilir (veranda, kapı önü): sadece ayağın altındaki zemin yapının kendisiyse ahşap
        return Physics.Raycast(p + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 3f, ~0, QueryTriggerInteraction.Ignore)
            && z.transform.parent != null && hit.transform.IsChildOf(z.transform.parent);
    }

    bool IsMovingFallback()
    {
        return Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
    }
}
