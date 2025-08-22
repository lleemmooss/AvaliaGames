using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Abstractions
{
    public interface IUnityOfWork
    {
        IUserRepository UserRepository { get; }

        IPublisherRepository PublisherRepository { get; }

        IGameRepository GameRepository { get; }

        IReviewRepository ReviewRepository { get; }

        Task CommitAsync();
    }
}
