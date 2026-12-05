using UnityEngine;
using UnityEngine.UI;

// Ekranın altında kısa süreli yazı ("Bu anahtar uymuyor", "Kürek alındı" ...).
public class HudMessage : MonoBehaviour
{
    static HudMessage instance;

    Text text;
    CanvasGroup group;
    float hideAt;
    string source;   // gösterilen yazının çevrilmemiş hali (dil değişince yeniden çevrilir)

    public static void Show(string message, float duration = 3f)
    {
        if (string.IsNullOrEmpty(message)) return;
        if (instance == null) Create();
        instance.source = message;
        instance.text.text = Loc.T(message);
        instance.hideAt = Time.unscaledTime + duration;   // görünürlüğü Update açar (aynı karede ipucu ekranı açılabilir)
    }

    static void Create()
    {
        var canvas = UiFactory.CreateCanvas("HudMessageUI", 110);
        instance = canvas.gameObject.AddComponent<HudMessage>();
        instance.group = canvas.gameObject.AddComponent<CanvasGroup>();
        instance.group.blocksRaycasts = false;
        instance.group.alpha = 0f;
        instance.text = UiFactory.Label("Message", canvas.transform, 32, TextAnchor.MiddleCenter,
            new Vector2(0.15f, 0.12f), new Vector2(0.85f, 0.2f), Vector2.zero, Vector2.zero);
        instance.text.fontStyle = FontStyle.Italic;
    }

    void OnEnable() => Loc.Changed += Retranslate;
    void OnDisable() => Loc.Changed -= Retranslate;
    void Retranslate() { if (text && !string.IsNullOrEmpty(source)) text.text = Loc.T(source); }

    // İpucu ekranı (ReadableView) açıkken yazı gizli bekler ve süresi işlemez; ekran kapanınca kalan süresince görünür.
    // Yoksa "Not defterine eklendi" yazısı ipucunun yorum satırıyla üst üste biniyordu.
    public static float Hold(bool blocked, float hideAt, float dt) => blocked ? hideAt + dt : hideAt;
    public static float TargetAlpha(bool blocked, float now, float hideAt) => !blocked && now <= hideAt ? 1f : 0f;

    void Update()
    {
        bool blocked = ReadableView.IsOpen;
        hideAt = Hold(blocked, hideAt, Time.unscaledDeltaTime);
        float target = TargetAlpha(blocked, Time.unscaledTime, hideAt);
        if (blocked) group.alpha = 0f;
        else if (target > 0f) group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.unscaledDeltaTime * 6f);
        else group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.unscaledDeltaTime * 1.5f);
    }
}
