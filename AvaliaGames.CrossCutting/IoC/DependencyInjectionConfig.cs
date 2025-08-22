using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Infrastructure;
using AvaliaGames.Infrastructure.Repositories;
using System;
using Unity;
using Unity.Injection;
using Unity.Lifetime;

namespace AvaliaGames.CrossCutting.IoC
{
    public static class DependencyInjectionConfig
    {
        public static void Register(IUnityContainer container)
        {
            //Injeção de dependência dos repositorios
            container.RegisterType<IUnityOfWork, UnitOfWork>();
            container.RegisterType<IUserRepository, UserRepository>();
            container.RegisterType<IPublisherRepository, PublisherRepository>();
            container.RegisterType<IGameRepository, GameRepository>();
            container.RegisterType<IPublisherRepository, PublisherRepository>();


            //Base de dados
            container.RegisterType<BlogDbContext>(new HierarchicalLifetimeManager());

        }
    }
}

