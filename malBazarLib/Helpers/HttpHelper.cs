using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Helpers
{
    public class HttpHelper
    {
        private readonly ILogger<HttpHelper> logger;
        private readonly HttpClient httpClient;

        public HttpHelper(ILogger<HttpHelper> logger, IConfiguration configuration)
        {
            this.logger = logger;
            httpClient = new HttpClient(new HttpClientHandler()
            {
                SslProtocols = SslProtocols.Tls12, //| SslProtocols.Tls11 | SslProtocols.Tls,
                ServerCertificateCustomValidationCallback = (message, certificate, chain, errors) => true
            });
            _ = int.TryParse(configuration.GetSection("Http:Timeout").Value, out int timeout);
            if (timeout == 0)
                timeout = 10;
            httpClient.Timeout = TimeSpan.FromSeconds(timeout);
        }

        public async Task<HttpResponseMessage> HttpMakeRequest(string URL, HttpMethod method, Dictionary<string, string> headers, string contentType, string request, int timeOut = 30)
        {
            //httpClient.Timeout = TimeSpan.FromMilliseconds(timeOut);
            var httpRequest = new HttpRequestMessage(method, URL)
            {
                Content = new StringContent(request, Encoding.UTF8, contentType)
            };

            foreach (var header in headers)
            {
                httpRequest.Headers.Add(header.Key, header.Value);
            }

            try
            {
                var response = await httpClient.SendAsync(httpRequest);
                return response;
            }
            catch (HttpRequestException ex)
            {
                logger.LogError("Error http request DateTime: {date} Exception: {Message}, Trace: {StackTrace}", DateTime.Now, ex.Message, ex.StackTrace);
                throw;
            }
        }
    }
}
