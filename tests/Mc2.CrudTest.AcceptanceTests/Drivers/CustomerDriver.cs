using Newtonsoft.Json;
using System.Text;

namespace Mc2.CrudTest.AcceptanceTests.Drivers
{
    public class CustomerDriver
    {
        private readonly HttpClient _client;
        public HttpResponseMessage? LastResponse { get; private set; }

        public CustomerDriver(HttpClient client)
        {
            _client = client;
        }

        public async Task<string?> GetLastResponseContentAsync()
        {
            return LastResponse != null ? await LastResponse.Content.ReadAsStringAsync() : null;
        }
    }
}
