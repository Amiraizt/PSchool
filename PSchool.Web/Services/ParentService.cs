using PSchool.Web.Models;
using PSchool.Web.Models.Parent;
using System.Net.Http.Json;
using System.Text.Json;

namespace PSchool.Web.Services
{
    public class ParentService
    {
        private readonly HttpClient _http;
        public ParentService(HttpClient http) => _http = http;

        public async Task<List<ParentModel>> GetParentsAsync()
        {
            try
            {
                var jsonString = await _http.GetAsync("api/Parent");
                var result = await _http.GetFromJsonAsync<GeneralResponse<List<ParentModel>>>("api/Parent");

                List<ParentModel>? parents = (List<ParentModel>)result.Data;
                return parents;

            }
            catch (Exception ex)
            {

            }

            return new();
        }
        public async Task<ParentModel> GetParentByIdAsync(int id)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<GeneralResponse<ParentModel>>($"api/Parent/GetById?id={id}");

                return result.Data;

            }
            catch (Exception ex)
            {

            }

            return new();
        }

        public async Task<GeneralResponse<ParentModel>> CreateParentAsync(CreateParentModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/Parent", model);
               
                    var result = await response.Content.ReadFromJsonAsync<GeneralResponse<ParentModel>>();
                    return result;

             

            }
            catch (Exception ex)
            {

            }

            return new();
        }
        public async Task<GeneralResponse<ParentModel>> UpdateParentAsync(ParentModel model)
        {
            try
            {
                var response = await _http.PutAsJsonAsync("api/Parent", model);

                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<ParentModel>>();
                return result;

            }
            catch (Exception ex)
            {

            }

            return new();
        }

        public async Task<GeneralResponse<ParentModel>> DeleteParentAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/Parent?id={id}");

                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<ParentModel>>();
                return result;

            }
            catch (Exception ex)
            {

            }

            return new();
        }



        public async Task<GeneralResponse<List<ParentLookupData>>> GetParentLookupAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<GeneralResponse<List<ParentLookupData>>>("api/parent/lookup");

                return result ?? new GeneralResponse<List<ParentLookupData>> { Success = false, Message = "Received null response for lookup." };
            }
            catch (Exception ex)
            {
                return new GeneralResponse<List<ParentLookupData>> { Success = false, Message = $"Lookup fetch failed: {ex.Message}" };
            }
        }
    }
}
