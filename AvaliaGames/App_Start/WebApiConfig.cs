using AvaliaGames.Web.Handlers;
using System.Web.Http;

namespace AvaliaGames
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Ativa rotas via atributos
            config.MapHttpAttributeRoutes();

            // Rotas tradicionais
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}

