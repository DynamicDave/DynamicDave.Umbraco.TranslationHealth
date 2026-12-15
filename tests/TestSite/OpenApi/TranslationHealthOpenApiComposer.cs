using DynamicDave.Umbraco.TranslationHealth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi;
using Umbraco.Cms.Api.Common.OpenApi;
using Umbraco.Cms.Api.Management.OpenApi;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace TestSite.OpenApi;

// Registers the package's OpenAPI document, used by `npm run generate-client` to generate the TypeScript client.
// Lives in the TestSite rather than the package, so sites that install the package do not get the document.
// Related documentation: https://docs.umbraco.com/umbraco-cms/tutorials/creating-a-backoffice-api
public class TranslationHealthOpenApiComposer : IComposer
{
    private const string ControllerNamespace = "DynamicDave.Umbraco.TranslationHealth.Controllers";

    public void Compose(IUmbracoBuilder builder) =>
        builder.AddBackOfficeOpenApiDocument(
            Constants.ApiName,
            document => document
                .WithTitle("Dynamic Dave Umbraco Translation Health Backoffice API")
                .WithBackOfficeAuthentication()
                .WithJsonOptions(global::Umbraco.Cms.Core.Constants.JsonOptionsNames.BackOffice)
                .ConfigureOpenApiOptions(options =>
                {
                    options.AddDocumentTransformer((doc, _, _) =>
                    {
                        doc.Info.Version = "1.0";
                        return Task.CompletedTask;
                    });

                    // Describe FileResult responses (the CSV and XLIFF downloads) as binary, like Umbraco's own documents do,
                    // instead of as a FileResult object.
                    options.AddSchemaTransformer((schema, context, _) =>
                    {
                        if (typeof(FileResult).IsAssignableFrom(context.JsonTypeInfo.Type))
                        {
                            schema.Type = JsonSchemaType.String;
                            schema.Format = "binary";
                            schema.Properties?.Clear();
                            schema.Required?.Clear();
                        }

                        return Task.CompletedTask;
                    });

                    // Operation IDs are the action names, so the generated TypeScript client has short method names.
                    options.AddOperationTransformer((operation, context, _) =>
                    {
                        if (context.Description.ActionDescriptor is ControllerActionDescriptor action
                            && action.ControllerTypeInfo.Namespace?.StartsWith(ControllerNamespace, StringComparison.Ordinal) is true)
                        {
                            operation.OperationId = action.ActionName;
                        }

                        return Task.CompletedTask;
                    });
                }));
}
