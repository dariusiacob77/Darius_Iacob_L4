using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Darius_Iacob_L4.Data;
using Darius_Iacob_L4.Models;
using static Darius_Iacob_L4.PricePredictionModel;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace Darius_Iacob_L4.Controllers
{
    public class PredictionController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructorul: Aici primim acces la baza de date
        public PredictionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Price()
        {
            return View(new ModelInput());
        }

        [HttpPost]
        public IActionResult Price(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();

            // Asigură-te că fișierul modelului este copiat în folderul de output
            ITransformer mlModel = mlContext.Model.Load("PricePredictionModel.mlnet", out var modelInputSchema);

            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);

            // Facem predicția
            ModelOutput result = predEngine.Predict(input);

            ViewBag.Price = result.Score;

            // --- Salvăm predicția în baza de date ---
            var history = new PredictionHistory
            {
                PaymentType = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };

            _context.PredictionHistories.Add(history);
            _context.SaveChanges();
            // ----------------------------------------

            return View(input);
        }

        // Metoda Dashboard cu filtre de dată (Sarcina de laborator)
        [HttpGet]
        public async Task<IActionResult> Dashboard(DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.PredictionHistories.AsQueryable();

            // Aplicăm filtrele
            if (fromDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= toDate.Value.Date.AddDays(1).AddTicks(-1));
            }

            // Calcule pe datele filtrate
            var totalPredictions = await query.CountAsync();

            var paymentTypeStats = await query
                .GroupBy(p => p.PaymentType)
                .Select(g => new PaymentTypeStat
                {
                    PaymentType = g.Key,
                    AveragePrice = g.Average(x => x.PredictedPrice),
                    Count = g.Count()
                })
                .ToListAsync();

            var allPredictions = await query
                .Select(p => p.PredictedPrice)
                .ToListAsync();

            var buckets = new List<PriceBucketStat>
            {
                new PriceBucketStat { Label = "0-10", Count = 0 },
                new PriceBucketStat { Label = "10-20", Count = 0 },
                new PriceBucketStat { Label = "20-30", Count = 0 },
                new PriceBucketStat { Label = "30-50", Count = 0 },
                new PriceBucketStat { Label = ">50", Count = 0 }
            };

            foreach (var price in allPredictions)
            {
                if (price < 10) buckets[0].Count++;
                else if (price < 20) buckets[1].Count++;
                else if (price < 30) buckets[2].Count++;
                else if (price < 50) buckets[3].Count++;
                else buckets[4].Count++;
            }

            var vm = new DashboardViewModel
            {
                TotalPredictions = totalPredictions,
                PaymentTypeStats = paymentTypeStats,
                PriceBuckets = buckets,
                FromDate = fromDate,
                ToDate = toDate
            };

            return View(vm);
        }
    }
}