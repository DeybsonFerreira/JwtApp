using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

namespace jwtApp.Extensions
{
    public static class ApiDocExtensions
    {
        public static WebApplication AddApiDocumentation(this WebApplication app)
        {
            // OpenAPI JSON  → /openapi/v1.json
            // Swagger UI    → /swagger
            // ReDoc         → /api-docs
            // Scalar        → /scalar/v1

            app.MapOpenApi();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
                options.DocumentTitle = "JWT MVP API";
                options.DisplayRequestDuration();
            });

            app.UseReDoc(options =>
            {
                options.SpecUrl("/openapi/v1.json");
                options.DocumentTitle = "JWT MVP API Docs";
            });

            app.MapScalarApiReference();


            return app;
        }

    }
}
