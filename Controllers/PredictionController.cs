using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using static Darius_Iacob_L4.PricePredictionModel;

namespace Darius_Iacob_L4.Controllers
{
    public class PredictionController : Controller
    {
        public IActionResult Price(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create prediction engine related to the loaded train model
            ITransformer mlModel =
           mlContext.Model.Load(@"..\PricePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,
           ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score;
            return View(input);
        }
    }
}
