using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http.Description;
using System.Linq;
using AvaliaGames.Web.Filters;

public class AddAuthorizationHeaderParameterOperationFilter : IOperationFilter
{
    public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
    {
        // Só adiciona se o endpoint exigir autenticação
        var hasAuthorize = apiDescription.ActionDescriptor.GetCustomAttributes<AuthorizeRoleAttribute>().Any() ||
                           apiDescription.ActionDescriptor.GetCustomAttributes<System.Web.Http.AuthorizeAttribute>().Any();

        if (!hasAuthorize)
            return;

        if (operation.parameters == null)
            operation.parameters = new List<Parameter>();

        operation.parameters.Add(new Parameter
        {
            name = "Authorization",
            @in = "header",
            type = "string",
            required = true,
            description = "Digite o token JWT no formato: Bearer {seu_token}"
        });
    }
}
