namespace KafeteryaSiparis.Api.Models;

/// <summary>Her iş günü tekrarlanan teslim aralığı. Kapasite, bir günde o aralıkta alınabilecek sipariş sayısıdır.</summary>
public class TeslimSaati
{
    public int Id { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
    public int Kapasite { get; set; }
    public bool Aktif { get; set; } = true;

    public ICollection<Siparis> Siparisler { get; set; } = [];
}
