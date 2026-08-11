using System.Security.Cryptography.X509Certificates;

namespace ECommerce.Validators
{
    public class CepValidator(HttpClient httpClient)
    {
        private readonly HttpClient _httpClient = httpClient;
        public async Task<bool> IsAValidCep(string cep)
        {
            cep = new string(cep.Where(char.IsDigit).ToArray()).Trim();
            if (cep.Length != 8)
                return false;

            var response = await _httpClient.GetAsync($"https://viacep.com/{cep}/json/");
            if(!response.IsSuccessStatusCode)
                return false;

            return response.IsSuccessStatusCode;
        }
    }
}
