using AvaliaGames.Application.Dtos.Publisher;
using AvaliaGames.Application.Dtos.User;
using AvaliaGames.Application.Services;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Domain.Models;
using AvaliaGames.Web.Filters;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace AvaliaGames.Controllers
{
    [RoutePrefix("api/publishers")]
    
    public class PublisherController : ApiController
    {
        private readonly PublisherService _publisherService;

        public PublisherController(PublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        // GET api/publishers
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            var publishers = await _publisherService.GetAllPublishers();
            var response = publishers.Select(p => new PublisherResponse
            {
                Id = p.Id,
                Name = p.Name,
                Country = p.Country,
                Url = p.Url
            });

            return Ok(response);
        }

        // GET api/publisher/{id}
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var publisher = await _publisherService.GetPublisherById(id);
            var response = new PublisherResponse
            {
                Id = publisher.Id,
                Name = publisher.Name,
                Country = publisher.Country,
                Url = publisher.Url
            };

            return Ok(response);
        }


        // POST api/publisher
        [HttpPost]
        [Route("")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Create(PublisherCreateRequest request)
        {

            

            var publisher = new Publisher
            {
                Name = request.Name,
                Country = request.Country,
                Url = request.Url
            };

            var createdPublisher = await _publisherService.CreatePublisher(publisher);

            var response = new PublisherResponse
            {
                Id = createdPublisher.Id,
                Name = createdPublisher.Name,
                Country = createdPublisher.Country,
                Url = createdPublisher.Url
            };

            return CreatedAtRoute("", new { id = response.Id }, response);
        }

        // PUT api/publishers/{id}
        [HttpPut]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Update(int id, PublisherUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest("ID do publisher inválido.");

            var publisher = new Publisher
            {
                Id = request.Id,
                Name = request.Name,
                Country = request.Country,
                Url = request.Url

            };

            var updatedPublisher = await _publisherService.UpdatePublisher(publisher);

            var response = new PublisherResponse
            {
                Id = updatedPublisher.Id,
                Name = updatedPublisher.Name,
                Country = updatedPublisher.Country,
                Url = updatedPublisher.Url
            };

            return Ok(response);
        }

        // DELETE api/publishers/{id}
        [HttpDelete]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Delete(int id)
        {
            var deletedUser = await _publisherService.DeletePublisher(id);

            var response = new PublisherResponse
            {
                Id = deletedUser.Id,
                Name = deletedUser.Name,
                Country = deletedUser.Country,
                Url = deletedUser.Url
            };

            return Ok(response);
        }

        // GET api/publishers/search?name=...
        [HttpGet]
        [Route("search")]
        public async Task<IHttpActionResult> Search([FromUri] string name)
        {
            var users = await _publisherService.GetPublishersByName(name);
            var response = users.Select(p => new PublisherResponse
            {
                Id = p.Id,
                Name = p.Name,
                Country = p.Country,
                Url = p.Url
            });

            return Ok(response);
        }
    }
}