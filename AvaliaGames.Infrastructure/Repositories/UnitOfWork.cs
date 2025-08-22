using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Infrastructure;
using AvaliaGames.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace AvaliaGames.Infrastructure.Repositories
{
    public class UnitOfWork : IUnityOfWork
    {
        public IUserRepository _userRepository;
        public IPublisherRepository _publisherRepository;
        public IGameRepository _gameRepository;
        public IReviewRepository _reviewRepository;
        private readonly BlogDbContext _blogDbContext;
        
        

        public UnitOfWork(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
            
        }

        public IUserRepository UserRepository
        {
            get
            {
                return _userRepository = _userRepository ?? new UserRepository(_blogDbContext);
            }
        }

        public IPublisherRepository PublisherRepository
        {
            get
            {
                return _publisherRepository = _publisherRepository ?? new PublisherRepository(_blogDbContext);
            }
        }

        public IGameRepository GameRepository
        {
            get
            {
                return _gameRepository = _gameRepository ?? new GameRepository(_blogDbContext);
            }
        }

        public IReviewRepository ReviewRepository
        {
            get
            {
                return _reviewRepository = _reviewRepository ?? new ReviewRepository(_blogDbContext);
            }
        }

        public async Task CommitAsync()
        {
            await _blogDbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _blogDbContext.Dispose();
        }
    }
}
