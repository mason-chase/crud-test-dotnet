using Bank.Application.Customers.Queries.GetById;
using System.Net.Http.Json;
namespace Mc2.CrudTest.Presentation.Client.Services;

public interface ICostumerService
{
    Task<List<CustomerGetDto>> GetList();
    Task<string> Create(CreateCustomerRequest request);
}

public class CostumerService : ICostumerService
{
    private readonly HttpClient _httpClient;

    public CostumerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CustomerGetDto>> GetList()
    {
        try
        {
            var url = $"api/Customers/list";

            return await _httpClient.GetFromJsonAsync<List<CustomerGetDto>>(url)
                   ?? new List<CustomerGetDto>();
        }
        catch (HttpRequestException)
        {
            return new List<CustomerGetDto>();
        }
    }
    public async Task<string> Create(CreateCustomerRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/Customers", request);

        var responseContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Response content: {responseContent}");
        return responseContent;
    }
}


public class CreateCustomerRequest
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string BankAccountNumber { get; set; }
}

public class Response
{
    public bool IsSuccess { get; set; }
    public int Value { get; set; }
    public string Error { get; set; }
}