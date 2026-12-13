using System.Collections;
using UnityEngine;

// Tarladaki kazı yeri: kürek + harita varken "E basılı tut" ile 3 saniye kazılır, gömülü kutu çıkar.
public class DigSpot : MonoBehaviour, IInteractable, IHoldInteractable, ISaveState
{
    public string requiredTool = ItemIds.Shovel;
    public string requiredClue = ItemIds.ClueMap;
    public float holdDuration = 3f;

    [Header("Görseller")]
    public GameObject mound;        // kazılmadan önceki kabarık toprak
    public GameObject hole;         // kazıdan sonra çukur
    public GameObject buriedObject; // ortaya çıkan kutu (içinde PickupItem)

    [Header("Yazılar")]
    public string noToolMessage = "Toprak burada biraz kabarık. Elimle kazamam, bir küreğe ihtiyacım var.";
    public string noClueMessage = "Rastgele kazmanın anlamı yok. Nereyi kazacağımı bilmem lazım.";
    public string doneMessage = "Küreğin ucu metale çarptı...";

    [Header("Ses (opsiyonel)")]
    public AudioClip digLoop;
    public AudioClip footstepsNearby;   // kazı ortasında yakında ayak sesi
    public float footstepsAt = 0.55f;

    bool dug;
    bool footstepsPlayed;
    AudioSource src;
    AudioClip[] digClips;   // digLoop yoksa: toprak adım sesleri, kalın perdeyle kürek vuruşu gibi
    float nextStrike;

    // Sahnede kazı sesi atanmamışsa (7 Aralık'a kadar kazı sessizdi): Resources/Footsteps (toprak)
    public static AudioClip[] DefaultDigClips() => Resources.LoadAll<AudioClip>("Footsteps");

    public float HoldDuration => holdDuration;

    void Awake()
    {
        if (hole != null) hole.SetActive(false);
        if (buriedObject != null) buriedObject.SetActive(false);
        if (digLoop == null) digClips = DefaultDigClips();
    }

    bool Ready => Progress.Has(requiredTool) && Progress.Has(requiredClue);

    public string GetPrompt()
    {
        if (dug) return null;
        return Ready ? "Kaz (basılı tut)" : "İncele";
    }

    public void Interact(Transform interactor)
    {
        if (dug || Ready) return; // hazırsa kazı basılı tutmayla olur
        HudMessage.Show(Progress.Has(requiredTool) ? noClueMessage : noToolMessage);
    }

    public bool CanHold(Transform interactor) => !dug && Ready;

    public void OnHoldProgress(float t)
    {
        if (digLoop != null)
        {
            if (src == null)
            {
                src = gameObject.AddComponent<AudioSource>();
                src.clip = digLoop;
                src.loop = true;
                src.outputAudioMixerGroup = GameAudio.Group(AudioChannel.SFX);
                GameAudio.Apply3D(src, 1.5f, 20f);
            }
            if (t > 0f && !src.isPlaying) src.Play();
            if (t <= 0f && src.isPlaying) src.Stop();
        }
        else if (t > 0f && digClips != null && digClips.Length > 0 && Time.time >= nextStrike)
        {
            nextStrike = Time.time + Random.Range(0.5f, 0.65f);
            GameAudio.PlayAt(digClips[Random.Range(0, digClips.Length)], transform.position, 0.9f, AudioChannel.SFX, 20f, 1.5f, true,
                             Random.Range(0.7f, 0.8f));
        }

        if (!footstepsPlayed && t >= footstepsAt && (footstepsNearby != null || digClips != null))
        {
            footstepsPlayed = true;
            // Oyuncu kamerası MainCamera etiketli değil (Camera.main boş): yönü MouseLook'tan al
            var look = FindAnyObjectByType<MouseLook>();
            var cam = look != null ? look.transform : transform;
            Vector3 behind = cam.position - Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized * 6f;
            if (footstepsNearby != null) GameAudio.PlayAt(footstepsNearby, behind, 1f, AudioChannel.SFX, 30f, 2f);
            else StartCoroutine(StepsBehind(behind));
        }
    }

    // Arkada, yavaşça uzaklaşan üç adım
    IEnumerator StepsBehind(Vector3 at)
    {
        for (int i = 0; i < 3; i++)
        {
            if (digClips == null || digClips.Length == 0) yield break;
            GameAudio.PlayAt(digClips[Random.Range(0, digClips.Length)], at, 0.8f - i * 0.15f, AudioChannel.SFX, 30f, 2f);
            yield return new WaitForSeconds(0.55f);
        }
    }

    public void OnHoldComplete(Transform interactor)
    {
        if (src != null) src.Stop();
        ShowDug();
        HudMessage.Show(doneMessage);
        SaveGame.Request();
    }

    void ShowDug()
    {
        dug = true;
        if (mound != null) mound.SetActive(false);
        if (hole != null) hole.SetActive(true);
        if (buriedObject != null) buriedObject.SetActive(true);
    }

    public string SaveState() => dug ? "1" : null;
    public void LoadState(string state) => ShowDug();
}
