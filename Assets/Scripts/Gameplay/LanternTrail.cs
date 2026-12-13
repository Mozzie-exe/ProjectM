using System;
using System.Linq;
using UnityEngine;

// Fener izi: kulübe anahtarı alınıp ahırdan çıkılınca uzakta bir gaz lambası yanar; yaklaşınca söner, ilerideki yanar.
// Sonuncusu kulübenin kapısında, kapı açılınca söner. Kimin yaktığı söylenmez. Kurallar TrailMath'te.
// Kurulum: Tools > Level > Build Lantern Trail (LanternTrailBuilder).
public class LanternTrail : MonoBehaviour, ISaveState
{
    [Serializable]
    public class Lamp
    {
        public Light light;
        public Renderer flame;
        public HeadlightGlare glare;
        public LampOutFx outFx;          // sönerken kor, duman ve ses

        float intensity;
        Color glareColor;

        public void Init()
        {
            intensity = light.intensity;
            if (glare != null) glareColor = glare.color;
            Set(0f);
        }

        public void Set(float k)
        {
            light.intensity = intensity * k;
            light.enabled = k > 0f;
            if (flame != null) flame.enabled = k > 0.5f;
            if (glare == null) return;
            glare.color = glareColor * k;
            glare.gameObject.SetActive(k > 0f);
        }
    }

    public Lamp[] lamps;
    public Bounds barn;                  // ahırın içindeyken iz başlamaz
    public Door shedDoor;
    public string requiredKey = ItemIds.KeyShed;

    public int Lit { get; private set; } = -1;

    Vector3[] spots;
    float fadeAt = -1f;                  // yanan lambanın sönmeye başladığı an
    bool closing, puffed;
    readonly PlayerView view = new PlayerView();

    void Awake()
    {
        foreach (var l in lamps) l.Init();
        spots = lamps.Select(l => l.light.transform.position).ToArray();
    }

    // Yanan lambanın sırası ya da "bitti"
    public string SaveState() => !enabled ? "bitti" : Lit >= 0 ? Lit.ToString() : null;
    public void LoadState(string state)
    {
        if (state == "bitti") enabled = false;
        else Lit = Mathf.Clamp(int.Parse(state), 0, lamps.Length - 1);
    }

    void Update()
    {
        if (!view.Refresh()) return;
        bool open = shedDoor != null && shedDoor.IsOpen;

        if (Lit < 0)
        {
            if (open) enabled = false;   // kulübeye izsiz girdi
            else if (TrailMath.Starts(Progress.Has(requiredKey), barn.Contains(view.Position), false))
                Lit = TrailMath.Next(spots, view.Position, 0);
            return;
        }

        if (open) closing = true;
        if (fadeAt < 0f)
        {
            if (!closing && TrailMath.Next(spots, view.Position, Lit) == Lit)
            {
                lamps[Lit].Set(1f - 0.25f * Mathf.PerlinNoise(Time.time * 2f, Lit + 0.5f));   // gaz alevi
                return;
            }
            fadeAt = Time.time;
            puffed = false;
            if (lamps[Lit].outFx != null) lamps[Lit].outFx.Flutter();
        }

        float t = Time.time - fadeAt;
        lamps[Lit].Set(WatchMath.LampGain(t));
        if (t < WatchMath.LampOutAt) return;
        if (!puffed)
        {
            puffed = true;
            if (lamps[Lit].outFx != null) lamps[Lit].outFx.Play();
        }
        if (closing) { enabled = false; return; }
        if (t < WatchMath.LampOutAt + TrailMath.DarkTime) return;
        Lit = TrailMath.Next(spots, view.Position, Lit);
        fadeAt = -1f;
    }
}
