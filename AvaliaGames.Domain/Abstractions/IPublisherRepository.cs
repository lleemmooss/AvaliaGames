using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Abstractions
{
    public interface IPublisherRepository
    {
        Task<IEnumerable<Publisher>> GetAllPublishers();

        Task<Publisher> GetPublisher(int publisherId);

        Task<Publisher> AddPublisher(Publisher publisher);

        Task<Publisher> UpdatePublisher(Publisher publisher);

        Task<Publisher> DeletePublisher(int publisherId);

        Task<IEnumerable<Publisher>> GetPublishersByName(string namePart);
    }
}
