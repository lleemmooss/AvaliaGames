using System;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using AvaliaGames.Infrastructure; // Para BlogDbContext

namespace AvaliaGames.Web.Filters
{
    public class SetDbContextUserFilter : ActionFilterAttribute
    {
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            try
            {
                // Obter o ClaimsPrincipal do usuário logado
                var principal = actionContext.RequestContext.Principal as ClaimsPrincipal;
                if (principal == null)
                {
                    await base.OnActionExecutingAsync(actionContext, cancellationToken);
                    return;
                }

                // Obter o UserId do claim
                var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == "Id");
                if (userIdClaim == null)
                {
                    await base.OnActionExecutingAsync(actionContext, cancellationToken);
                    return;
                }

                var userIdStr = userIdClaim.Value;
                var userIdBytes = Encoding.UTF8.GetBytes(userIdStr);

                // Usar uma instância temporária do BlogDbContext
                using (var dbContext = new BlogDbContext())
                {
                    var sqlConn = dbContext.Database.Connection as SqlConnection;
                    if (sqlConn != null && sqlConn.State == System.Data.ConnectionState.Closed)
                        await sqlConn.OpenAsync(cancellationToken);

                    using (var cmd = sqlConn.CreateCommand())
                    {
                        cmd.CommandText = "SET CONTEXT_INFO @UserId";
                        cmd.Parameters.Add(new SqlParameter("@UserId", System.Data.SqlDbType.VarBinary, 128) { Value = userIdBytes });
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch
            {
                // Não falhar o controller caso algo dê errado
            }

            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
    }
}
