using UnityEngine;

// Evin zincirli ön kapısı: hiçbir anahtar açmaz, denenince ArrivalScare'e haber verir
[RequireComponent(typeof(Door))]
public class KnockDoor : MonoBehaviour, IDoorLock
{
    public ArrivalScare scare;

    public bool TryUnlock(Transform interactor)
    {
        if (scare != null) scare.DoorTried();
        return false;
    }
}
