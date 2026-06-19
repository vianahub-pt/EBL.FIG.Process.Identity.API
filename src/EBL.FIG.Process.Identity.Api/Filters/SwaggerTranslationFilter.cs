using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Interfaces;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Globalization;
using System.Text.Json;

namespace EBL.FIG.Process.Identity.Api.Filters;

public static class SwaggerTranslationFilter
{
    private static readonly Dictionary<string, Dictionary<string, string>> _translationsCache = new();
    private static readonly object _lock = new();
    private const string OriginalTagNameExtension = "x-original-tag-name";

    public static void ApplyTranslations(OpenApiDocument swaggerDoc, string culture, IWebHostEnvironment environment)
    {
        try
        {
            if (swaggerDoc == null)
                return;

            if (string.IsNullOrWhiteSpace(culture))
                culture = CultureInfo.CurrentUICulture.Name;

            Log.Information("[SwaggerTranslation] Applying translations for culture: {Culture}", culture);

            var translations = LoadTranslations(culture);
            if (translations == null || translations.Count == 0)
            {
                Log.Warning("[SwaggerTranslation] No translations found for culture: {Culture}", culture);
                return;
            }

            TranslateApiInfo(swaggerDoc.Info, translations, environment);

            foreach (var path in swaggerDoc.Paths)
            {
                foreach (var operation in path.Value.Operations.Values)
                {
                    TranslateOperation(operation, translations);
                }
            }

            if (swaggerDoc.Components?.Schemas != null)
            {
                foreach (var schema in swaggerDoc.Components.Schemas.Values)
                {
                    TranslateSchema(schema, translations);
                }
            }

            if (swaggerDoc.Components?.SecuritySchemes != null)
            {
                foreach (var securityScheme in swaggerDoc.Components.SecuritySchemes.Values)
                {
                    TranslateSecurityScheme(securityScheme, translations);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[SwaggerTranslation] Error translating Swagger document");
        }
    }

    private static Dictionary<string, string>? LoadTranslations(string culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
            culture = CultureInfo.CurrentUICulture.Name;

        if (_translationsCache.TryGetValue(culture, out var cached))
            return cached;

        lock (_lock)
        {
            if (_translationsCache.TryGetValue(culture, out cached))
                return cached;

            try
            {
                var basePath = AppContext.BaseDirectory;
                var localizationPath = Path.Combine(basePath, "Localization");

                if (!Directory.Exists(localizationPath))
                {
                    Log.Warning("[SwaggerTranslation] Localization folder not found: {Path}", localizationPath);
                    _translationsCache[culture] = new Dictionary<string, string>();
                    return _translationsCache[culture];
                }

                var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var commonFile = Path.Combine(localizationPath, $"common.{culture}.json");

                if (!File.Exists(commonFile))
                {
                    Log.Warning("[SwaggerTranslation] File not found for culture {Culture}: {File}", culture, commonFile);
                    commonFile = string.Empty;
                }

                if (!string.IsNullOrEmpty(commonFile))
                {
                    try
                    {
                        var json = File.ReadAllText(commonFile, System.Text.Encoding.UTF8);
                        var options = new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip };
                        var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json, options);
                        if (dict != null && dict.Count > 0)
                        {
                            foreach (var kvp in dict)
                                merged[kvp.Key] = kvp.Value;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "[SwaggerTranslation] Error loading translation file {File}", commonFile);
                    }
                }

                if (merged.Count == 0)
                {
                    if (!culture.Equals("pt-PT", StringComparison.OrdinalIgnoreCase))
                    {
                        var fallback = LoadTranslations("pt-PT");
                        _translationsCache[culture] = fallback ?? new Dictionary<string, string>();
                        return _translationsCache[culture];
                    }

                    _translationsCache[culture] = new Dictionary<string, string>();
                    return _translationsCache[culture];
                }

                _translationsCache[culture] = merged;
                return merged;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "[SwaggerTranslation] Error loading translations for culture: {Culture}", culture);
                _translationsCache[culture] = new Dictionary<string, string>();
                return _translationsCache[culture];
            }
        }
    }

    private static void TranslateApiInfo(OpenApiInfo info, Dictionary<string, string> translations, IWebHostEnvironment environment)
    {
        if (info == null) return;

        var titleKey = environment.IsProduction()
            ? "Swagger.Api.Title.Production"
            : environment.IsStaging()
                ? "Swagger.Api.Title.Staging"
                : "Swagger.Api.Title.Development";

        var descriptionKey = environment.IsProduction()
            ? "Swagger.Api.Description.Production"
            : environment.IsStaging()
                ? "Swagger.Api.Description.Staging"
                : "Swagger.Api.Description.Development";

        info.Title = GetTranslation(translations, titleKey, info.Title);
        info.Description = GetTranslation(translations, descriptionKey, info.Description);

        if (info.Contact != null)
        {
            info.Contact.Name = GetTranslation(translations, "Swagger.Api.Contact.Name", info.Contact.Name);
        }

        if (info.License != null)
        {
            info.License.Name = GetTranslation(translations, "Swagger.Api.License.Name", info.License.Name);
        }
    }

    private static void TranslateOperation(OpenApiOperation operation, Dictionary<string, string> translations)
    {
        if (operation == null) return;

        operation.Summary = GetTranslation(translations, operation.Summary, operation.Summary);
        operation.Description = GetTranslation(translations, operation.Description, operation.Description);

        if (operation.Parameters != null)
        {
            foreach (var param in operation.Parameters)
            {
                param.Description = GetTranslation(translations, $"Swagger.Parameter.{param.Name}.Description", param.Description);
            }
        }

        if (operation.Responses != null)
        {
            foreach (var response in operation.Responses)
            {
                response.Value.Description = GetTranslation(translations, $"Swagger.Response.{response.Key}.Description", response.Value.Description);
            }
        }

        if (operation.Tags != null)
        {
            for (int i = 0; i < operation.Tags.Count; i++)
            {
                var tag = operation.Tags[i];
                var originalTagName = GetOriginalTagName(tag);
                var translatedName = GetTranslation(translations, $"Swagger.Tag.{originalTagName}", originalTagName);

                if (!string.Equals(tag.Name, translatedName, StringComparison.Ordinal))
                {
                    operation.Tags[i] = new OpenApiTag
                    {
                        Name = translatedName,
                        Description = tag.Description,
                        ExternalDocs = tag.ExternalDocs,
                        Extensions = new Dictionary<string, IOpenApiExtension>(tag.Extensions)
                    };
                }
            }
        }
    }

    private static string GetOriginalTagName(OpenApiTag tag)
    {
        if (tag.Extensions.TryGetValue(OriginalTagNameExtension, out var extension)
            && extension is OpenApiString originalTagName
            && !string.IsNullOrWhiteSpace(originalTagName.Value))
        {
            return originalTagName.Value;
        }

        tag.Extensions[OriginalTagNameExtension] = new OpenApiString(tag.Name);
        return tag.Name;
    }

    private static void TranslateSchema(OpenApiSchema schema, Dictionary<string, string> translations)
    {
        if (schema == null) return;

        var schemaId = schema.Title ?? schema.Reference?.Id;
        if (!string.IsNullOrEmpty(schemaId))
        {
            schema.Description = GetTranslation(translations, $"Swagger.Schema.{schemaId}.Description", schema.Description);
        }

        if (schema.Properties != null)
        {
            foreach (var prop in schema.Properties)
            {
                prop.Value.Description = GetTranslation(translations, $"Swagger.Property.{prop.Key}.Description", prop.Value.Description);
            }
        }
    }

    private static void TranslateSecurityScheme(OpenApiSecurityScheme securityScheme, Dictionary<string, string> translations)
    {
        if (securityScheme == null) return;

        securityScheme.Description = GetTranslation(translations, "Swagger.Security.Bearer.Description", securityScheme.Description);
    }

    private static string GetTranslation(Dictionary<string, string> translations, string key, string? defaultValue)
    {
        if (string.IsNullOrEmpty(key) || translations == null)
            return defaultValue ?? string.Empty;

        if (translations.TryGetValue(key, out var translation) && !string.IsNullOrEmpty(translation))
            return translation;

        return defaultValue ?? string.Empty;
    }
}
