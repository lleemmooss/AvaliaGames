using AvaliaGames.CrossCutting.IoC;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using Unity.Mvc5;

namespace AvaliaGames
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            var container = new UnityContainer();
            DependencyInjectionConfig.Register(container);

            // MVC
            DependencyResolver.SetResolver(new Unity.Mvc5.UnityDependencyResolver(container));

            // Web API (se tiver)
            GlobalConfiguration.Configuration.DependencyResolver = new Unity.WebApi.UnityDependencyResolver(container);

            // Swagger (se for Web API 2)
            GlobalConfiguration.Configure(WebApiConfig.Register);

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }


    }


}
