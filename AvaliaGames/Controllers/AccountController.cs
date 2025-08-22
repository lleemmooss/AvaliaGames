using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;

namespace AvaliaGAMES.Controllers
{
    public class AccountController : Controller
    {
        [HttpPost]
        public async Task<ActionResult> LoginApi(string username, string password)
        {
            using (var client = new HttpClient())
            {
                var loginObj = new { username, password };
                var content = new StringContent(JsonConvert.SerializeObject(loginObj), System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://localhost:44373/api/login", content); // sua API
                if (!response.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = "Usuário ou senha inválidos." });
                }

                var data = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync());
                string token = data.Token;
                string role = data.Role;

                // Cria cookie de autenticação Forms
                FormsAuthentication.SetAuthCookie(username, false);

                // Armazena role no session
                Session["role"] = role;

                return Json(new { success = true, token, role });
            }
        }

        [HttpPost]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
