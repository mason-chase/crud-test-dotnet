using Mc2.CrudTest.Application.Customers.DTOs;
using System.Net.Http.Json;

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

        public async Task CreateCustomerAsync(string firstName, string lastName, string email, string phone, string iban, DateTime dob)
        {
            var payload = new
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone,
                BankAccountNumber = iban,
                DateOfBirth = dob.ToString("yyyy-MM-dd")
            };

            LastResponse = await _client.PostAsJsonAsync("api/customer", payload);
        }
        public async Task<HttpResponseMessage> UpdateCustomerAsync(Guid id, string firstName, string lastName, string email, string phone, string iban, DateTime dob)
        {
            var payload = new
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone,
                BankAccountNumber = iban,
                DateOfBirth = dob.ToString("yyyy-MM-dd")
            };

            return await _client.PutAsJsonAsync($"api/customers/{id}", payload);
        }

        public async Task<CustomerDto?> GetCustomerByEmailAsync(string email)
        {
            var response = await _client.GetAsync($"api/customer/by-email?email={Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }

        public async Task<string?> GetLastResponseContentAsync()
        {
            return LastResponse != null ? await LastResponse.Content.ReadAsStringAsync() : null;
        }
    }
}
