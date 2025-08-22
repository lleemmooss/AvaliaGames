using System.Web.Http;
using WebActivatorEx;
using AvaliaGames;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace AvaliaGames
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "AvaliaGames");
                    c.OperationFilter<SwaggerFileUploadFilter>();

                    // Configura o esquema de autenticação Bearer
                    c.ApiKey("Bearer")
                        .Description("Digite o token JWT aqui. Exemplo: Bearer {seu_token}")
                        .Name("Authorization")
                        .In("header");
                })
                .EnableSwaggerUi(c =>
                {
                    // Ativa o botão Authorize para inserir o token uma vez
                    c.EnableApiKeySupport("Authorization", "header");
                    
                });
        }
    }
}


