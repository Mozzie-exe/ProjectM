using UnityEngine;

// Tarladaki korkuluklar oyuncu bakmazken ona döner. Aile fotoğrafından önce yakından görülen tek bir korkuluk, bir kez;
// fotoğraftan sonra dördü de, her bakılmadığında. Kurallar WatchMath'te.
// Kurulum: Tools > Level > Build Scarecrow Watch (ScarecrowWatchBuilder).
public class ScarecrowWatch : MonoBehaviour
{
    public Transform[] crows;

    const float MinStep = 3f;            // zaten oyuncuya bakıyorsa collider boşuna oynamasın
    const float FirstTurnMin = 45f;      // tek seferlik dönüş fark edilecek kadar büyük olsun

    bool[] noticed;
    bool firstTurnUsed;
    readonly PlayerView view = new PlayerView();

    void Awake() { noticed = new bool[crows != null ? crows.Length : 0]; }

    void LateUpdate()
    {
        if (!view.Refresh()) return;     // sinematikte oyuncu kamerası kapalı
        bool photo = Progress.Has(ItemIds.CluePhoto);
        for (int i = 0; i < noticed.Length; i++)
        {
            var c = crows[i];
            if (c == null) continue;
            float dist = view.FlatDistance(c.position);
            float angle = view.Angle(c);
            if (dist < WatchMath.NoticeDistance && angle < view.HalfAngle) noticed[i] = true;

            bool unseen = WatchMath.Unseen(angle, view.HalfAngle, dist, WatchMath.ArmHalfWidth);
            if (!WatchMath.ShouldTurn(unseen, dist, photo, noticed[i], firstTurnUsed)) continue;
            float yaw = WatchMath.FacingYaw(c.position, view.Position);
            float now = WatchMath.FacingYaw(Vector3.zero, c.rotation * Vector3.down);
            if (Mathf.Abs(Mathf.DeltaAngle(now, yaw)) < (photo ? MinStep : FirstTurnMin)) continue;
            c.rotation = Quaternion.Euler(270f, yaw, 0f);
            firstTurnUsed = true;
        }
    }
}
