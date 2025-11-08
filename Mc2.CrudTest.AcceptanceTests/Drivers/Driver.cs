using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Mc2.CrudTest.AcceptanceTests.Drivers
{
    public class Driver : IDisposable
    {
        public HttpClient Client { get; }

        public Driver()
        {
            Client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7045/")
            };
        }

        public async Task<HttpResponseMessage> PostCustomerAsync(object customer)
        {
            return await Client.PostAsJsonAsync("api/customers", customer);
        }

        public async Task<HttpResponseMessage> GetCustomersAsync()
        {
            return await Client.GetAsync("api/customers");
        }

        public async Task<HttpResponseMessage> DeleteCustomerAsync(Guid id)
        {
            return await Client.DeleteAsync($"api/customers/{id}");
        }

        public void Dispose()
        {
            Client.Dispose();
        }
    }
}
