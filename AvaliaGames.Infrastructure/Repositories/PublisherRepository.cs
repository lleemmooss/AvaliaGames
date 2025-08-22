using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace AvaliaGames.Infrastructure.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        protected readonly BlogDbContext _blogDbContext;
        public PublisherRepository(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
        }

        public async Task<Publisher> AddPublisher(Publisher publisher)
        {
            if (publisher == null)
                throw new InvalidOperationException("Publisher não encontrado");
            _blogDbContext.Publishers.Add(publisher);
            await _blogDbContext.SaveChangesAsync();
            return publisher;
        }

        public async Task<Publisher> DeletePublisher(int publisherId)
        {
            var publisher = await _blogDbContext.Publishers.FindAsync(publisherId);
            if (publisher == null)
                throw new InvalidOperationException("Publisher não encontrado");
            _blogDbContext.Publishers.Remove(publisher);
            await _blogDbContext.SaveChangesAsync();
            return publisher;
        }

        public async Task<Publisher> GetPublisher(int publisherId)
        {
            var publisher = await _blogDbContext.Publishers.FindAsync(publisherId);
            if (publisher == null)
                throw new InvalidOperationException("Publisher não encontrado");
            return publisher;
        }

        public async Task<IEnumerable<Publisher>> GetAllPublishers()
        {
            var publisherList = await _blogDbContext.Publishers.ToListAsync();
            return publisherList ?? Enumerable.Empty<Publisher>();
        }

        public async Task<Publisher> UpdatePublisher(Publisher publisher)
        {
            var existingPublisher = await _blogDbContext.Publishers.FindAsync(publisher.Id);
            if (existingPublisher == null)
                throw new InvalidOperationException("Publisher não encontrado");
            existingPublisher.Name = publisher.Name;
            existingPublisher.Country = publisher.Country;
            existingPublisher.Url = publisher.Url;
            await _blogDbContext.SaveChangesAsync();
            return existingPublisher;

        }

        public async Task<IEnumerable<Publisher>> GetPublishersByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return await GetAllPublishers(); // retorna todos se não informar nada

            return await _blogDbContext.Publishers
                .Where(u => u.Name.Contains(namePart))
                .ToListAsync();
        }
    }
}
