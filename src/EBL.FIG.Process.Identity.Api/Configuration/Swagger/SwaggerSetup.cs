using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using EBL.FIG.Process.Identity.Api.Filters;
using EBL.FIG.Process.Identity.Domain.Interfaces.Base;

namespace EBL.FIG.Process.Identity.Api.Configuration.Swagger;

public static class SwaggerSetup
{
    private const string DefaultEndpointName = "Identity API v1";
    private const string DefaultDocumentTitle = "API Identity - Documentação";

    public static IServiceCollection AddSwagger(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        // Bind Swagger settings from appsettings
        var swaggerSettings = new SwaggerSettings();
        configuration.GetSection("Swagger").Bind(swaggerSettings);

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            // Define title and description based on environment via chaves de tradução
            string titleKey;
            string descriptionKey;

            if (environment.IsProduction())
            {
                titleKey = "Swagger.Api.Title.Production";
                descriptionKey = "Swagger.Api.Description.Production";
            }
            else if (environment.IsStaging())
            {
                titleKey = "Swagger.Api.Title.Staging";
                descriptionKey = "Swagger.Api.Description.Staging";
            }
            else
            {
                titleKey = "Swagger.Api.Title.Development";
                descriptionKey = "Swagger.Api.Description.Development";
            }

            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = titleKey,
                Version = "v1",
                Description = descriptionKey,
                Contact = new OpenApiContact
                {
                    Name = "Swagger.Api.Contact.Name",
                    Email = "support@vianahub.pt",
                    Url = new Uri("https://vianahub.pt")
                },
                License = new OpenApiLicense
                {
                    Name = "Swagger.Api.License.Name",
                    Url = new Uri("https://vianahub.pt/license")
                }
            });

            options.UseAllOfToExtendReferenceSchemas();
            options.CustomSchemaIds(type => (type.FullName ?? type.Name).Replace('.', '_'));

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Swagger.Security.Bearer.Description"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            options.EnableAnnotations();
            options.OperationFilter<FileUploadOperationFilter>();
        });

        return services;
    }

    /// <summary>
    /// Configura o Swagger UI com suporte a multi-idiomas.
    /// Não deve ser chamado em ambiente Production.
    /// </summary>
    public static void UseSwaggerConfiguration(this WebApplication app, IWebHostEnvironment environment)
    {
        if (environment.IsProduction())
            throw new InvalidOperationException("Swagger não pode ser habilitado em ambiente Production.");

        app.UseMiddleware<Middleware.SwaggerLocalizationMiddleware>(
            new List<string> { "pt-PT", "en-US", "es-ES" }
        );

        app.UseSwagger(c =>
        {
            c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
            {
                if (httpReq.Path.StartsWithSegments("/swagger"))
                {
                    swaggerDoc.SecurityRequirements.Clear();

                    var culture = httpReq.HttpContext.Items.TryGetValue("SwaggerCulture", out var swaggerCulture)
                        ? swaggerCulture?.ToString() ?? "pt-PT"
                        : "pt-PT";

                    SwaggerTranslationFilter.ApplyTranslations(swaggerDoc, culture, environment);
                }
            });
        });

        app.UseSwaggerUI(options =>
        {
            var localization = app.Services.GetService<ILocalizationService>();
            var endpointName = localization?.GetMessage("Swagger.UI.EndpointName", "v1") ?? DefaultEndpointName;
            options.SwaggerEndpoint("/swagger/v1/swagger.json", endpointName);
            options.RoutePrefix = "swagger";
            options.DocumentTitle = localization?.GetMessage("Swagger.UI.DocumentTitle") ?? DefaultDocumentTitle;
            options.DisplayRequestDuration();
            options.EnableDeepLinking();
            options.EnableFilter();
            options.ShowExtensions();
            options.EnableValidator();
            options.DocExpansion(DocExpansion.None);
            options.InjectStylesheet("/swagger-ui/custom.css");
            options.InjectJavascript("/swagger-ui/custom.js");
        });
    }
}
