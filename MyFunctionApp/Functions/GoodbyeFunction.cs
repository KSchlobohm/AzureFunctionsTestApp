using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFunctionApp.Functions
{
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Azure.WebJobs.Extensions.Http;
    using Microsoft.Extensions.Logging;

    namespace MyFunctionApp.Functions
    {
        // Static function (no DI service) using the same route paradigm as GreetingFunction
        public static class GoodbyeFunction
        {
            [FunctionName("GoodbyeFunction")]
            public static async Task<IActionResult> Run(
                [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = "goodbye/{name?}")]
                HttpRequest req,
                string? name,
                ILogger log)
            {
                log.LogInformation("Processing GoodbyeFunction request.");

                // Route param takes precedence; fallback to query string
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = req.Query["name"];
                }

                // Fallback to JSON body: { "name": "value" }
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
                            // Ignore JSON parse errors in this sample
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    return new BadRequestObjectResult("Please provide a name in the route (/api/goodbye/{name}), query string (?name=), or request body ({ \"name\": \"value\" }).");
                }

                var farewell = $"Goodbye {name}, have a great day";
                return new OkObjectResult(farewell);
            }
        }
    }
}
