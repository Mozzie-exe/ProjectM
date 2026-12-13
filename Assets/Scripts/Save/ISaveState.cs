// Kayda giren sahne objesi. SaveState null dönerse "değişmedi" demektir, kayda yazılmaz.
// LoadState sessizdir: ses, yazı ve animasyon yok, obje doğrudan son haline gelir.
public interface ISaveState
{
    string SaveState();
    void LoadState(string state);
}
