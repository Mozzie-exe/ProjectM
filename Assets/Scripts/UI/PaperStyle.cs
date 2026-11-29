// İpucu kağıdının okuma ekranında nasıl açılacağı (ClueItem > Paper).
[System.Serializable]
public class PaperStyle
{
    [UnityEngine.Range(0, 3)]
    [UnityEngine.Tooltip("Kat sayısı: 0 katsız, 1 ikiye, 2 üçe, 3 dörde katlı")]
    public int folds = 1;

    [UnityEngine.Tooltip("Sert (fotoğraf gibi): çevirirken esnemez, durgunken kıvrılmaz")]
    public bool stiff = false;
}
