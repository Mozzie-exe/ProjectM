using UnityEngine;

// İncelenebilir ipucu: ekranda büyük gösterir ve not defterine ekler. İstenirse alınıp sahneden kalkar.
public class ClueItem : MonoBehaviour, IInteractable
{
    public Notebook.Entry entry = new Notebook.Entry();
    public string prompt = "İncele";
    public bool removeAfterReading = false;

    [Header("Şart (opsiyonel)")]
    public string requiredId = "";
    [TextArea] public string gatedMessage = "";

    [Tooltip("Okununca envantere de bir şey eklensin mi (ör. harita)")]
    public string grantItemId = "";

    public AudioClip paperSound;

    [Header("Okuma ekranında kağıt")]
    [Tooltip("Kaç katlı açılır; fotoğraf gibi sert mi")]
    public PaperStyle paper = new PaperStyle();
    public PaperSoundSet paperSounds;

    [Header("Seslendirme (Wayne'in iç sesi)")]
    [Tooltip("İpucu açılınca çalar; yazı ekranda yorum olarak kalır")]
    public AudioClip voiceLine;
    [Range(0f, 1f)] public float voiceVolume = 1f;

    public string GetPrompt() => prompt;

    public void Interact(Transform interactor)
    {
        if (!Progress.Has(requiredId))
        {
            HudMessage.Show(gatedMessage);
            return;
        }

        var clip = paperSound;
        if (clip == null)
        {
            var papers = Resources.LoadAll<AudioClip>("Paper");   // sahnede ses atanmamışsa kağıt alma seslerinden biri
            if (papers.Length > 0) clip = papers[Random.Range(0, papers.Length)];
        }
        if (clip != null) GameAudio.PlayAt(clip, transform.position, 1f, AudioChannel.SFX, 12f, 1f);
        if (Notebook.Instance != null) Notebook.Instance.Add(entry);
        if (!string.IsNullOrEmpty(grantItemId) && PlayerInventory.Instance != null)
            PlayerInventory.Instance.Add(grantItemId, entry.title);

        ReadableView.Show(entry, paper, paperSounds);
        ClueVoice.Play(voiceLine, voiceVolume);
        if (removeAfterReading) gameObject.SetActive(false);
    }
}
