using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
namespace Library.WebApi.Middlewares
{
    public class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        public  Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            if (document.Components == null)
            {
                document.Components = new OpenApiComponents();
            }
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Name = "Authorization",
            };
            var Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            };
            var securityScheme = new OpenApiSecurityScheme
            {
                Reference = Reference,
             
            };
            var securityRequirement = new OpenApiSecurityRequirement
            {
                [securityScheme] = new List<string>()
            };
            document.SecurityRequirements.Add(securityRequirement);
            return Task.CompletedTask;
        }
    }
}
