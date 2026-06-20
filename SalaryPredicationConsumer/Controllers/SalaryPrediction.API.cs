using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using SalaryPredicationConsumer.Models;

namespace SalaryPredicationConsumer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryPredictionController : ControllerBase
    {
        private readonly
           PredictionEnginePool
           <EmployeeInput,
           SalaryPrediction>  _predictionEngine;

        public SalaryPredictionController(
            PredictionEnginePool<
            EmployeeInput,
            SalaryPrediction>
            predictionEngine)
        {
            _predictionEngine =
            predictionEngine;
        }

        [HttpPost]
        public IActionResult Predict(
        EmployeeInput input)
        {
            var result =
            _predictionEngine
            .Predict(modelName:"SalaryModel",example:input);

            return Ok(
            new
            {
                PredictedSalary =
                result.Score
            });
        }
    }
}
