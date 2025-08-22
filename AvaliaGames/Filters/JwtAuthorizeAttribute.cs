using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.IdentityModel.Tokens.Jwt;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Application.Services;
using System.Threading;

namespace AvaliaGames.Web.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        public UserRole[] AllowedRoles { get; set; }

        public JwtAuthorizeAttribute(params UserRole[] roles)
        {
            AllowedRoles = roles;
        }

        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            try
            {
                string token = null;

                // 1) Tenta pegar o header padrão
                var authHeader = actionContext.Request.Headers.Authorization;
                if (authHeader != null && authHeader.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
                {
                    token = authHeader.Parameter;
                }

                // 2) Se estiver vazio, tenta pegar manualmente (IIS pode remover o header)
                if (string.IsNullOrEmpty(token) && HttpContext.Current != null)
                {
                    var manualHeader = HttpContext.Current.Request.Headers["Authorization"];
                    if (!string.IsNullOrEmpty(manualHeader) && manualHeader.StartsWith("Bearer "))
                        token = manualHeader.Substring("Bearer ".Length);
                }

                if (string.IsNullOrEmpty(token))
                    return false;

                // 3) Valida o token e extrai claims
                var principal = TokenService.ValidateToken(token); // Deve retornar ClaimsPrincipal
                if (principal == null || !principal.Identity.IsAuthenticated)
                    return false;

                // 4) Atualiza contexto
                Thread.CurrentPrincipal = principal;
                if (HttpContext.Current != null)
                    HttpContext.Current.User = principal;
                if (actionContext.Request.GetRequestContext() != null)
                    actionContext.RequestContext.Principal = principal;

                // 5) Valida roles
                if (AllowedRoles != null && AllowedRoles.Length > 0)
                {
                    var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
                    if (roleClaim == null)
                        return false;

                    if (!Enum.TryParse<UserRole>(roleClaim.Value, out var userRole))
                        return false;

                    return AllowedRoles.Contains(userRole);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Forbidden, new
            {
                Message = "Você não tem permissão para acessar este recurso."
            });
        }
    }
}
