using BlazorApp1.Models;
using Microsoft.Win32;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace BlazorApp1.Services
{
    public class UserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> Login(ForLogin forLogin)
        {
            var response= await _httpClient.PostAsJsonAsync("api/User/login",forLogin);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> Register(ForRegistration forReg)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/User/register", forReg);
              
                Console.WriteLine(response.StatusCode.ToString());
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        public async Task Logout()
        {
            await _httpClient.PostAsync("api/User/logout", null);
        }
    }
}
