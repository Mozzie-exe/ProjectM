using UnityEngine;

// Ev–ahır yolu: ahırın önünde yanan lamba, oyuncu yaklaşırken iki kez titreyip söner; ardından ahırdan tek bir kapı
// çarpması. Yolun kenarında, ağaçların arasında duran korkuluk yaklaşınca ya da ahır olayından sonra, oyuncu bakmazken
// kaybolur. Kurallar WatchMath'te. Kurulum: Tools > Level > Build Scarecrow Watch (ScarecrowWatchBuilder).
public class RoadScare : MonoBehaviour, ISaveState
{
    public Light lamp;
    public Renderer flame;               // camın içindeki alev
    public HeadlightGlare glare;         // uzaktan okunan parlama
    public LampOutFx outFx;              // sönerken kor, duman ve ses
    public Transform crow;
    public Transform bangPoint;
    public BarnScare barn;
    public AudioClip bang;

    public bool LampOut { get; private set; }

    float lampIntensity, firedAt = -1f;
    Color glareColor;
    bool banged;
    readonly PlayerView view = new PlayerView();

    void Awake()
    {
        if (lamp != null) lampIntensity = lamp.intensity;
        if (glare != null) glareColor = glare.color;
    }

    void Update()
    {
        UpdateLamp();
        UpdateCrow();
    }

    // "lamba söndü;korkuluk gitti"
    public string SaveState()
    {
        bool gone = crow != null && !crow.gameObject.activeSelf, fired = LampOut || firedAt >= 0f;
        return gone || fired ? (fired ? "1;" : "0;") + (gone ? "1" : "0") : null;
    }

    public void LoadState(string state)
    {
        if (state[0] == '1' && lamp != null) { SetLamp(0f); LampOut = banged = true; }
        if (state[2] == '1' && crow != null) crow.gameObject.SetActive(false);
    }

    void UpdateLamp()
    {
        if (banged || lamp == null) return;
        if (firedAt < 0f)
        {
            if (!view.Refresh()) return;
            // Kapı lamba sönmeden açıldıysa olay geçmiştir: lamba sessizce söner
            if (barn != null && barn.door != null && barn.door.IsOpen) { SetLamp(0f); LampOut = banged = true; return; }
            Vector3 p = lamp.transform.position;
            if (!WatchMath.LampTrigger(view.FlatDistance(p), view.Sees(p)))
            {
                SetLamp(1f - 0.25f * Mathf.PerlinNoise(Time.time * 2f, 0.5f));   // gaz alevi
                return;
            }
            firedAt = Time.time;
            if (outFx != null) outFx.Flutter();
            var ambience = FindAnyObjectByType<HorrorAmbience>();
            if (ambience != null) ambience.Hold("Ahira_Yaklasma", 60f);   // çarpma tek başına duyulsun
        }
        float t = Time.time - firedAt;
        SetLamp(WatchMath.LampGain(t));
        if (t >= WatchMath.LampOutAt && !LampOut)
        {
            LampOut = true;
            if (outFx != null) outFx.Play();
        }
        if (t < WatchMath.LampOutAt + WatchMath.BangDelay) return;
        banged = true;
        if (bang != null && bangPoint != null)
            GameAudio.PlayAt(bang, bangPoint.position, 0.9f, AudioChannel.SFX, 80f, 10f, false, 0.85f);
    }

    void SetLamp(float k)
    {
        lamp.intensity = lampIntensity * k;
        lamp.enabled = k > 0f;
        if (flame != null) flame.enabled = k > 0.5f;
        if (glare == null) return;
        glare.color = glareColor * k;
        glare.gameObject.SetActive(k > 0f);
    }

    void UpdateCrow()
    {
        if (crow == null || !crow.gameObject.activeSelf || !view.Refresh()) return;
        float dist = view.FlatDistance(crow.position);
        if (dist >= WatchMath.RoadCrowNear && !(barn != null && barn.Fired)) return;
        if (WatchMath.Unseen(view.Angle(crow), view.HalfAngle, dist, WatchMath.ArmHalfWidth)) crow.gameObject.SetActive(false);
    }
}
