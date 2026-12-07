using UnityEngine;
using UnityEngine.EventSystems;

// Ayarlar'da aç/kapa ve seçim satırı (Y ters, Tam ekran, Altyazı, Dil): A/D veya sol/sağ ok -1/+1,
// Enter ve tık +1. Yukarı/aşağı gezinmeyi aynı objedeki Selectable yapar.
public class MenuChoice : MonoBehaviour, IMoveHandler, IPointerClickHandler, ISubmitHandler
{
    public System.Action<int> onStep;

    public void OnMove(AxisEventData e)
    {
        if (e.moveDir == MoveDirection.Left) onStep?.Invoke(-1);
        else if (e.moveDir == MoveDirection.Right) onStep?.Invoke(1);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left) onStep?.Invoke(1);
    }

    public void OnSubmit(BaseEventData e) => onStep?.Invoke(1);
}
