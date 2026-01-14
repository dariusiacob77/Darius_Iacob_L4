using System.Collections.Generic;

namespace Darius_Iacob_L4.Models
{
    public class DashboardViewModel
    {
        // Numărul total de intrări din baza de date
        public int TotalPredictions { get; set; }

        // Lista pentru primul tabel/grafic (statistici per tip de plată)
        public List<PaymentTypeStat> PaymentTypeStats { get; set; } = new();

        // Lista pentru al doilea grafic (distribuția prețurilor)
        public List<PriceBucketStat> PriceBuckets { get; set; } = new();

        // --- Proprietăți noi pentru filtrul de dată (Sarcina de laborator) ---
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}