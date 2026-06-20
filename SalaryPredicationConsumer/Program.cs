using Microsoft.Extensions.ML;
using SalaryPredicationConsumer.Models;

namespace SalaryPredicationConsumer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddControllers();
            builder.Services
       .AddPredictionEnginePool
       <EmployeeInput, SalaryPrediction>()
       .FromFile(
       modelName: "SalaryModel",
       filePath: "MLModels/SalaryModel.zip",
       watchForChanges: true);

            var app = builder.Build();
            app.MapControllers();
            app.UseSwagger();
            app.MapSwaggerUI();
            app.Run();
        }
    }
}
