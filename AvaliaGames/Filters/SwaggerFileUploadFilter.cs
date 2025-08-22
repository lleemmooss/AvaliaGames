using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Web.Http.Description;

public class SwaggerFileUploadFilter : IOperationFilter
{
    public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
    {
        if (apiDescription.RelativePath.Contains("upload/image") && operation.parameters != null)
        {
            operation.consumes.Clear();
            operation.consumes.Add("multipart/form-data");

            operation.parameters = new List<Parameter>
            {
                new Parameter
                {
                    name = "file",
                    @in = "formData",
                    description = "Arquivo de imagem",
                    required = true,
                    type = "file"
                }
            };
        }
    }
}
