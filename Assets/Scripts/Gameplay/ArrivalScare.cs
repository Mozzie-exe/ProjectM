using UnityEngine;

// İlk 5 dakika: kontrol oyuncuya geçince hedef yazısı, evin penceresinde bir an yanan ışık ve siluet, posta kutusunun
// tıkırdayan kapağı, zincirli ön kapıya içeriden vurulması. Kurallar ArrivalMath'te.
// Kurulum: Tools > Level > Build Arrival (ArrivalScareBuilder).
public class ArrivalScare : MonoBehaviour, ISaveState
{
    [Header("Wayne'in düşünceleri")]
    public string goalFirst = "\"Işıklar sönmeden gel\" yazıyordu. Geç kaldım.";
    public string goalSecond = "Eve bakmalıyım.";
    public string mailHint = "İçeride biri var... Yoldaki posta kutusuna bakmalıyım.";
    public string barnHint = "İçeride biri var... Yedek anahtarlar ahırda olabilir.";

    [Header("Pencere")]
    public Light windowLight;
    public GameObject figure;
    public Transform window;
    public AudioClip windowHit;

    [Header("Posta kutusu")]
    public Transform mailbox;
    public AudioClip[] lidSounds;

    [Header("Ön kapı")]
    public Transform door;
    public Transform doorLeaf;
    public AudioClip knock;

    public bool WindowDone { get; private set; }
    public bool KnocksDone { get; private set; }

    readonly PlayerView view = new PlayerView();
    float controlAt = -1f, windowAt = -1f, windowIntensity, nextLid, knockAt = -1f;
    int goals, knocked;
    bool wasNear;
    Quaternion leafRest;

    void Awake()
    {
        windowIntensity = windowLight.intensity;
        leafRest = doorLeaf.localRotation;
        SetWindow(0f);
    }

    void Update()
    {
        bool playing = view.Refresh();
        if (playing && controlAt < 0f) controlAt = Time.time;
        if (controlAt < 0f) return;
        if (playing) UpdateGoal();
        UpdateWindow(playing);
        UpdateLid(playing);
        UpdateDoor(playing);
    }

    // "pencere;kapı". Hedef yazıları kayıttan dönünce bir daha çıkmaz
    public string SaveState() => (WindowDone || windowAt >= 0f ? "1;" : "0;") + (knockAt >= 0f ? "1" : "0");
    public void LoadState(string state)
    {
        goals = 2;
        if (state[0] == '1') { WindowDone = true; SetWindow(0f); }
        if (state[2] == '1') { KnocksDone = true; knockAt = 0f; }
    }

    void UpdateGoal()
    {
        if (goals > 1) return;
        float t = Time.time - controlAt;
        if (goals == 0 && t >= 1.2f) { goals = 1; HudMessage.Show(goalFirst, 4.2f); }
        else if (goals == 1 && t >= 5.8f) { goals = 2; HudMessage.Show(goalSecond, 4f); }
    }

    void UpdateWindow(bool playing)
    {
        if (WindowDone) return;
        float dist = view.FlatDistance(window.position);
        if (windowAt < 0f)
        {
            if (!playing || ReadableView.IsOpen) return;
            if (!ArrivalMath.WindowStarts(dist, view.AngleTo(window.position), view.Sees(window.position))) return;
            windowAt = Time.time;
            GameAudio.PlayAt(windowHit, window.position, 0.5f, AudioChannel.SFX, 150f, 25f, false);
        }
        float t = Time.time - windowAt;
        if (t >= ArrivalMath.WindowTime || dist < ArrivalMath.WindowMin) { SetWindow(0f); WindowDone = true; return; }
        SetWindow(ArrivalMath.WindowGain(t));
    }

    void SetWindow(float k)
    {
        windowLight.intensity = windowIntensity * k;
        windowLight.enabled = k > 0f;
        figure.SetActive(k > 0f);
    }

    void UpdateLid(bool playing)
    {
        if (!playing || Time.time < nextLid || lidSounds.Length == 0 || Progress.Has(ItemIds.ClueMail)) return;
        if (nextLid > 0f)
            GameAudio.PlayAt(lidSounds[Random.Range(0, lidSounds.Length)], mailbox.position, Random.Range(0.45f, 0.7f),
                             AudioChannel.SFX, 60f, 5f, false, Random.Range(0.93f, 1.05f));
        // Rüzgâr gibi: bazen art arda iki kez, sonra ara
        nextLid = Time.time + (Random.value < 0.35f ? Random.Range(0.3f, 0.6f) : Random.Range(2f, 4.5f));
    }

    public void DoorTried()
    {
        if (knockAt < 0f) knockAt = Time.time + ArrivalMath.KnockDelay;
        else if (KnocksDone) ShowHint();
    }

    void UpdateDoor(bool playing)
    {
        if (KnocksDone) return;
        if (knockAt < 0f)
        {
            if (!playing) return;
            float d = view.FlatDistance(door.position);
            if (d <= ArrivalMath.DoorNear) wasNear = true;
            else if (wasNear && d >= ArrivalMath.DoorLeave) knockAt = Time.time;
            return;
        }
        float t = Time.time - knockAt;
        if (knocked < ArrivalMath.Knocks && t >= knocked * ArrivalMath.KnockGap)
        {
            GameAudio.PlayAt(knock, door.position, 1f, AudioChannel.SFX, 45f, 5f, false, 1f - 0.03f * knocked);
            knocked++;
        }
        float since = knocked > 0 ? t - (knocked - 1) * ArrivalMath.KnockGap : -1f;
        doorLeaf.localRotation = leafRest * Quaternion.Euler(0f, ArrivalMath.Shake(since), 0f);
        if (knocked < ArrivalMath.Knocks || since < ArrivalMath.HintDelay) return;
        doorLeaf.localRotation = leafRest;
        KnocksDone = true;
        ShowHint();
    }

    // Kulübe anahtarını bulan oyuncu nereye gideceğini biliyor
    void ShowHint()
    {
        if (Progress.Has(ItemIds.KeyShed)) return;
        HudMessage.Show(Progress.Has(ItemIds.ClueMail) ? barnHint : mailHint, 5f);
    }
}
