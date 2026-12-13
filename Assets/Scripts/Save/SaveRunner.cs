using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Otomatik kaydı yürütür: istek gelince oyuncu serbest kalana kadar bekleyip yazar, köşede kısa "Kaydedildi" gösterir.
// Oyuncunun son güvenli yerini de o tutar (merdiven ya da sandalye ortasında kaydedilirse oraya dönülür).
public class SaveRunner : MonoBehaviour
{
    public static SaveRunner Instance { get; private set; }

    const float Delay = 1.5f;            // arka arkaya gelen istekler tek kayıtta toplansın
    const float NoteTime = 1.8f;
    const string SavedText = "Kaydedildi";

    float requestedAt = -1f, noteUntil = -1f;
    bool started, hasSafe;
    Vector3 safePos;
    float safeYaw;
    MouseLook look;
    PlayerMovement move;
    CharacterController cc;
    EndCinematic ending;
    readonly PlayerView view = new PlayerView();
    Text note;
    CanvasGroup noteGroup;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => Instance = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Instance != null) return;
        var go = new GameObject("SaveRunner");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<SaveRunner>();
    }

    void OnEnable() => SceneManager.sceneLoaded += OnScene;
    void OnDisable() => SceneManager.sceneLoaded -= OnScene;

    void OnScene(Scene s, LoadSceneMode m)
    {
        started = hasSafe = false;
        requestedAt = -1f;
        look = null;
    }

    // Kontrol oyuncuda ve son sinematik başlamadı
    public bool InGame => started && look != null && !MainMenu.IsOpen && (ending == null || !ending.Started);

    public void Request() { if (requestedAt < 0f) requestedAt = Time.time; }

    public void Loaded(SaveGame.Data d)
    {
        requestedAt = -1f;
        safePos = d.position;
        safeYaw = d.yaw;
        hasSafe = true;
    }

    public bool Save()
    {
        if (!InGame) return false;
        var body = look.playerBody;
        requestedAt = -1f;
        return SaveGame.Write(SaveGame.Capture(hasSafe ? safePos : body.position, hasSafe ? safeYaw : body.eulerAngles.y, look.Pitch));
    }

    void Update()
    {
        UpdateNote();
        if (!view.Refresh()) return;
        if (!started)
        {
            look = FindAnyObjectByType<MouseLook>();
            if (look == null) return;
            move = look.playerBody.GetComponent<PlayerMovement>();
            cc = look.playerBody.GetComponent<CharacterController>();
            ending = FindAnyObjectByType<EndCinematic>(FindObjectsInactive.Include);
            started = true;
            Request();   // oyun başı: sinematik bir daha izlenmesin
        }
        if (PlayerControlLock.IsLocked) return;
        if (cc.enabled && move.enabled && move.IsGrounded)
        {
            safePos = look.playerBody.position;
            safeYaw = look.playerBody.eulerAngles.y;
            hasSafe = true;
        }
        if (requestedAt >= 0f && hasSafe && Time.time - requestedAt >= Delay && Save()) noteUntil = Time.unscaledTime + NoteTime;
    }

    void UpdateNote()
    {
        if (noteUntil < 0f) return;
        if (note == null)
        {
            var canvas = UiFactory.CreateCanvas("SaveNoteUI", 105);
            noteGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            noteGroup.blocksRaycasts = false;
            noteGroup.alpha = 0f;
            note = UiFactory.Label("Saved", canvas.transform, 22, TextAnchor.MiddleRight,
                new Vector2(0.7f, 0.03f), new Vector2(0.97f, 0.08f), Vector2.zero, Vector2.zero);
        }
        note.text = Loc.T(SavedText);
        bool show = Time.unscaledTime < noteUntil;
        noteGroup.alpha = Mathf.MoveTowards(noteGroup.alpha, show ? 0.55f : 0f, Time.unscaledDeltaTime * 1.2f);
        if (!show && noteGroup.alpha <= 0f) noteUntil = -1f;
    }
}
