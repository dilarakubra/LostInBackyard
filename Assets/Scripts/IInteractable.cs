// Tüm etkileşilebilir objeler bu interface'i implemente eder.
// Yeni bir obje eklemek istediğinde sadece bu interface'i implement et — PlayerInteraction'a dokunman gerekmez.

public interface IInteractable
{
    string PromptText { get; }          // "[E] Aç", "[E] Bak" gibi ipucu
    void OnInteract();                   // E'ye basınca çalışır
    void OnPlayerEnter();                // Oyuncu yaklaşınca
    void OnPlayerExit();                 // Oyuncu uzaklaşınca
}
