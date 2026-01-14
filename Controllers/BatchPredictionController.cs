using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Darius_Iacob_L4.Models;
using static Darius_Iacob_L4.PricePredictionModel;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Linq;

namespace Darius_Iacob_L4.Controllers
{
    public class BatchPredictionController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public BatchPredictionController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Batch()
        {
            var vm = new BatchPredictionViewModel();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Batch(BatchPredictionViewModel model)
        {
            if (model.File == null || model.File.Length == 0)
            {
                model.ErrorMessage = "Vă rugăm să selectați un fișier CSV.";
                return View(model);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var tempFilePath = Path.Combine(uploadsFolder, Guid.NewGuid().ToString() + ".csv");

            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                model.File.CopyTo(stream);
            }

            var mlContext = new MLContext();
            ITransformer mlModel = mlContext.Model.Load("PricePredictionModel.mlnet", out var inputSchema);

            var dataView = mlContext.Data.LoadFromTextFile<ModelInput>(
                path: tempFilePath,
                hasHeader: true,
                separatorChar: ',');

            var predictionsDataView = mlModel.Transform(dataView);

            var predictions = mlContext.Data.CreateEnumerable<ModelOutput>(
                predictionsDataView,
                reuseRowObject: false)
                .ToList();

            System.IO.File.Delete(tempFilePath);

            model.Predictions = predictions;
            return View(model);
        }
    }
}