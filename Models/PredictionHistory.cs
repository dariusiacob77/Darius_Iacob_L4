using System;
using System.ComponentModel.DataAnnotations;

namespace Darius_Iacob_L4.Models
{
    public class PredictionHistory
    {
        [Key]
        public int Id { get; set; }

        // Tipul de plată (Cash, Card, etc.)
        public string PaymentType { get; set; } = string.Empty;

        // Prețul prezis de modelul ML
        public float PredictedPrice { get; set; }

        // Data când a fost făcută predicția (necesară pentru filtrul de dată din sarcina finală)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}