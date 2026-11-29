using UnityEngine;

// Okuma ekranındaki kağıdın sesleri (ClueItem > Paper Sounds). SFX kanalından, 2B çalar.
[CreateAssetMenu(menuName = "Audio/Paper Sound Set", fileName = "PaperSounds")]
public class PaperSoundSet : ScriptableObject
{
    [Tooltip("Kağıt açılmaya başlarken")] public AudioClip unfold;
    [Tooltip("Her kat açılırken")] public AudioClip foldTick;
    [Tooltip("R ile çevirirken")] public AudioClip flip;
    [Tooltip("Kapanırken")] public AudioClip close;
    [Range(0f, 1f)] public float volume = 0.8f;
}
