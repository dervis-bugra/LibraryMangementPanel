using System.Net.Http.Headers;
namespace Library.WebUI.Handlers
{
    public class JwtForwardingHandler: DelegatingHandler
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public JwtForwardingHandler(IHttpContextAccessor contextAccessor) { _contextAccessor = contextAccessor; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        { 
            var token =_contextAccessor.HttpContext?.User?.FindFirst("ApiToken")?.Value;
            if(!string.IsNullOrEmpty(token) ) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return base.SendAsync(request, cancellationToken);
        }
    }
}
