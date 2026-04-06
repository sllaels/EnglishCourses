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
        public async Task<string> Register(ForRegistration forReg)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/User/register", forReg);
              
                Console.WriteLine(response.StatusCode.ToString());
                if(!response.IsSuccessStatusCode)  return null;
                var res = await response.Content.ReadFromJsonAsync<RegistrationResponce>();
                return res?.UserId;
            }
            catch
            {
                return null;
            }
        }
        public async Task Logout()
        {
            await _httpClient.PostAsync("api/User/logout", null);
        }
        public async Task<List<Notification>> GetNotification(string userId)
        {
            return await _httpClient.GetFromJsonAsync<List<Notification>>($"api/User/notification/{userId}");
            
        }
    }
}
