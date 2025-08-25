using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using MyFunctionApp.Services;

namespace MyFunctionApp.Functions
{
    public static class GreetingFunction
    {
        [FunctionName("GreetingFunction")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = "greet/{name?}")]
            HttpRequest req,
            string? name,
            ILogger log,
            IMyService myService)
        {
            log.LogInformation("Processing GreetingFunction request.");

            // Try query string if route param wasn't provided
            if (string.IsNullOrWhiteSpace(name))
            {
                name = req.Query["name"];
            }

            // Try request body as JSON: { "name": "value" }
            if (string.IsNullOrWhiteSpace(name) && req.Body != null)
            {
                using var reader = new StreamReader(req.Body);
                var body = await reader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        var data = JsonSerializer.Deserialize<Dictionary<string, string>>(body);
                        if (data != null && data.TryGetValue("name", out var fromBody))
                        {
                            name = fromBody;
                        }
                    }
                    catch
                    {
                        // Ignore JSON parse errors for a simple sample
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return new BadRequestObjectResult("Please provide a name in the route (/api/greet/{name}), query string (?name=), or request body ({ \"name\": \"value\" }).");
            }

            var greeting = myService.GetGreeting(name);
            return new OkObjectResult(greeting);
        }
    }
}