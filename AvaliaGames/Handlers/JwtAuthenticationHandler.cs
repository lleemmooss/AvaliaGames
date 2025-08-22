using System;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AvaliaGames.Application.Services;

namespace AvaliaGames.Web.Handlers
{
    public class JwtAuthenticationHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            System.Diagnostics.Debug.WriteLine("JwtAuthenticationHandler executado");
            var authHeader = request.Headers.Authorization;

            if (authHeader != null && authHeader.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
            {
                var token = authHeader.Parameter;

                try
                {
                    var principal = TokenService.ValidateToken(token); // deve retornar ClaimsPrincipal
                    if (principal != null)
                    {
                        // Atualiza Thread principal
                        Thread.CurrentPrincipal = principal;

                        // Atualiza contexto HTTP (necessário para AuthorizeAttribute)
                        if (HttpContext.Current != null)
                            HttpContext.Current.User = principal;

                        // Atualiza RequestContext do Web API
                        if (request.GetRequestContext() != null)
                            request.GetRequestContext().Principal = principal;
                    }
                }
                catch
                {
                    // Token inválido ou expirado -> continua sem autenticação
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
