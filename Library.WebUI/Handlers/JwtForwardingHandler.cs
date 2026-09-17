using Library.EntityLayer.Identity;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace Library.WebUI.Handlers
{
    public class JwtForwardingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public JwtForwardingHandler(IHttpContextAccessor contextAccessor) { _contextAccessor = contextAccessor; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _contextAccessor.HttpContext?.User?.FindFirst(ApiClaims.Token)?.Value;
            var refreshToken = _contextAccessor.HttpContext?.User?.FindFirst(ApiClaims.RefreshToken)?.Value;
            var expireRaw = _contextAccessor.HttpContext?.User?.FindFirst(ApiClaims.Expiration)?.Value;

            if (!string.IsNullOrEmpty(refreshToken)
                && DateTime.TryParseExact(expireRaw, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expireDate)
                && expireDate <= DateTime.UtcNow.AddSeconds(30))
            {
                var yeniToken = await YenileAsync(refreshToken, cancellationToken);
                if (!string.IsNullOrEmpty(yeniToken)) token = yeniToken;
            }

            if (!string.IsNullOrEmpty(token)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }

        // Access token'in suresi dolduysa API'den yeni bir cift alir ve cerezi gunceller.
        // Basarisiz olursa null doner; cagiran taraf eski token'la devam eder ve 401 alir.
        private async Task<string?> YenileAsync(string refreshToken, CancellationToken cancellationToken)
        {
            var httpContext = _contextAccessor.HttpContext;
            if (httpContext == null) return null;

            // Handler'in omru istekten uzun oldugu icin scoped servisler constructor'da tutulamaz;
            // o an gecerli istegin kapsamindan isteniyorlar.
            var clientFactory = httpContext.RequestServices.GetRequiredService<IHttpClientFactory>();
            var userManager = httpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
            var signInManager = httpContext.RequestServices.GetRequiredService<SignInManager<AppUser>>();

            // Yenileme istegi handler'siz istemciyle gider; ayni handler kullanilsaydi sonsuz dongu olurdu.
            var client = clientFactory.CreateClient("LibraryApiNoAuth");
            var content = new StringContent(
                JsonConvert.SerializeObject(new { refreshToken }), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("Auth/RefreshToken", content, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<dynamic>(body);
            string yeniToken = result!.token;
            string yeniRefreshToken = result!.refreshToken;

            var user = await userManager.GetUserAsync(httpContext.User);
            if (user == null) return null;

            // Rotation nedeniyle eski refresh token olduruldu; yenisi cereze yazilmazsa
            // bir sonraki yenileme istegi 401 alir.
            var claims = new List<Claim>
            {
                new Claim(ApiClaims.Token, yeniToken),
                new Claim(ApiClaims.RefreshToken, yeniRefreshToken),
                new Claim(ApiClaims.Expiration, DateTime.UtcNow.AddMinutes(1).ToString("o"))
            };
            await signInManager.SignInWithClaimsAsync(user, isPersistent: false, claims);

            return yeniToken;
        }
    }
}
