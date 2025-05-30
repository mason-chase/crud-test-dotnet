using Mc2.CrudTest.Application.Customers.DTOs;
using Mc2.CrudTest.Presentation.Server.Contracts.DTOs;
using System.Net.Http.Json;
using System.Text.Json;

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
        public async Task UpdateCustomerAsync(UpdateCustomerDto dto)
        {
            LastResponse = await _client.PutAsJsonAsync($"api/customer/{dto.Id}", dto);
        }

        public async Task DeleteCustomerAsync(Guid id)
        {
            LastResponse = await _client.DeleteAsync($"api/customer/{id}");
        }

        public async Task<CustomerDto?> GetCustomerAsync(Guid id)
        {
            var response = await _client.GetAsync($"api/customer/{id}");
            LastResponse = response;
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }

        public async Task GetAllCustomersAsync()
        {
            LastResponse = await _client.GetAsync("api/customer");
        }

        public async Task<CustomerDto?> GetCustomerByEmailAsync(string email)
        {
            var response = await _client.GetAsync($"api/customer/by-email?email={Uri.EscapeDataString(email)}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }

        public async Task<Guid> ExtractCustomerIdFromLastResponseAsync()
        {
            LastResponse.EnsureSuccessStatusCode();

            if (!LastResponse.Headers.Location?.Segments.Last().Any() ?? true)
                throw new InvalidOperationException("Location header is missing or invalid.");

            var idSegment = LastResponse.Headers.Location.Segments.Last();

            if (!Guid.TryParse(idSegment, out var customerId))
                throw new FormatException($"Invalid GUID format in Location header: '{idSegment}'");

            return customerId;
        }

        public async Task<string?> GetLastResponseContentAsync()
        {
            return LastResponse != null ? await LastResponse.Content.ReadAsStringAsync() : null;
        }
    }
}
