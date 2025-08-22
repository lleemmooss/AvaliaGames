using AvaliaGames.Application.DTOs;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Web.Filters;
using Swashbuckle.Swagger.Annotations;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace AvaliaGames.Application.Controllers
{
    [RoutePrefix("api/upload")]
    public class UploadController : ApiController
    {
        /// <summary>
        /// Upload de imagem
        /// </summary>
        /// <returns>Retorna a URL da imagem salva no servidor</returns>
        [HttpPost]
        [Route("image")]
        [JwtAuthorize(UserRole.Admin)]
        [SwaggerOperation("UploadImage")]
        public async Task<IHttpActionResult> UploadImage()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;

                if (httpRequest.Files.Count == 0)
                    return BadRequest("Nenhum arquivo enviado.");

                var file = httpRequest.Files[0];

                // Validar tipo de arquivo 
                if (!file.ContentType.StartsWith("image/"))
                    return BadRequest("Apenas arquivos de imagem são permitidos.");

                // Gerar nome único para o arquivo
                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                // Caminho físico da pasta no servidor
                var filePath = HttpContext.Current.Server.MapPath("~/wwwroot/img/" + fileName);

                // Salvar arquivo
                file.SaveAs(filePath);

                // Retornar URL para o frontend
                var url = $"{Request.RequestUri.GetLeftPart(UriPartial.Authority)}/wwwroot/img/{fileName}";

                return Ok(new UploadResponse { Url = url });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
