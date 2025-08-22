using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Services
{
    public class PublisherService
    {
        private readonly IUnityOfWork _unityOfWork;

        public PublisherService(IUnityOfWork unityOfWork)
        {
            _unityOfWork = unityOfWork;
        }

        // Retorna todos os publisehrs
        public async Task<IEnumerable<Publisher>> GetAllPublishers()
        {
            return await _unityOfWork.PublisherRepository.GetAllPublishers();
        }

        // Retorna um publisher por Id
        public async Task<Publisher> GetPublisherById(int id)
        {
            var user = await _unityOfWork.PublisherRepository.GetPublisher(id);
            if (user == null)
                throw new KeyNotFoundException($"Publisher com Id {id} não encontrado.");
            return user;
        }

        // Cria um novo Publisher
        public async Task<Publisher> CreatePublisher(Publisher publisher)
        {
            if (publisher == null)
                throw new ArgumentNullException(nameof(publisher));

            
            return await _unityOfWork.PublisherRepository.AddPublisher(publisher);
        }

        // Atualiza um publisher existente
        public async Task<Publisher> UpdatePublisher(Publisher publisher)
        {
            if (publisher == null)
                throw new ArgumentNullException(nameof(publisher));

            var existingPublisher = await _unityOfWork.PublisherRepository.GetPublisher(publisher.Id);
            if (existingPublisher == null)
                throw new KeyNotFoundException($"Publisher com Id {publisher.Id} não encontrado.");

            return await _unityOfWork.PublisherRepository.UpdatePublisher(publisher);
        }

        // Deleta um publisher por Id
        public async Task<Publisher> DeletePublisher(int id)
        {
            var existingPublisher = await _unityOfWork.PublisherRepository.GetPublisher(id);
            if (existingPublisher == null)
                throw new KeyNotFoundException($"Publisher com Id {id} não encontrado.");

            return await _unityOfWork.PublisherRepository.DeletePublisher(id);
        }

        public async Task<IEnumerable<Publisher>> GetPublishersByName(string namePart)
        {
            return await _unityOfWork.PublisherRepository.GetPublishersByName(namePart);
        }
    }
}

