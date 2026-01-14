using Microsoft.AspNetCore.Http;
using Microsoft.ML;
using System.Collections.Generic;
using static Darius_Iacob_L4.PricePredictionModel; 

namespace Darius_Iacob_L4.Models
{
    public class BatchPredictionViewModel
    {
        public IFormFile? File { get; set; }
        public List<ModelOutput>? Predictions { get; set; }
        public string? ErrorMessage { get; set; }
    }
}