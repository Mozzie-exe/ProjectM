using UnityEngine;

// Oyuncunun ne gördüğünü soran olaylar için: oyuncu kamerası (MainCamera etiketli değil, MouseLook'tan alınır),
// görüş açısı ve bir noktanın bakış yönüne açısı.
public class PlayerView
{
    Camera cam;
    float nextSearch;

    public Vector3 Position { get; private set; }
    public float HalfAngle { get; private set; }

    // Oyuncu kamerası yoksa ya da kapalıysa (menü, sinematik) false
    public bool Refresh()
    {
        if (cam == null)
        {
            if (Time.unscaledTime < nextSearch) return false;
            nextSearch = Time.unscaledTime + 0.5f;
            var look = Object.FindAnyObjectByType<MouseLook>();
            if (look != null) cam = look.GetComponentInChildren<Camera>();
            if (cam == null) return false;
        }
        if (!cam.isActiveAndEnabled) return false;
        Position = cam.transform.position;
        HalfAngle = WatchMath.HalfView(cam.fieldOfView, cam.aspect);
        return true;
    }

    public float FlatDistance(Vector3 p) => new Vector2(p.x - Position.x, p.z - Position.z).magnitude;

    public float AngleTo(Vector3 p) => Vector3.Angle(cam.transform.forward, p - Position);

    // Korkuluğun dibine, kol hizasına ve şapkasına olan açıların en küçüğü: herhangi biri görünürse görünüyordur
    public float Angle(Transform crow)
    {
        float h = 2.8f * crow.lossyScale.y;
        return Mathf.Min(AngleTo(crow.position), Mathf.Min(AngleTo(crow.position + Vector3.up * h * 0.6f),
                         AngleTo(crow.position + Vector3.up * h)));
    }

    // Ekranda ve arada gövde ya da duvar yok (p'nin kendi yakınındaki yüzeyler sayılmaz)
    public bool Sees(Vector3 p)
    {
        if (AngleTo(p) > HalfAngle * 0.8f) return false;
        Vector3 to = p - Position;
        return !Physics.Raycast(Position + to.normalized * 0.6f, to.normalized, Mathf.Max(0f, to.magnitude - 1.2f), ~0,
                                QueryTriggerInteraction.Ignore);
    }
}
