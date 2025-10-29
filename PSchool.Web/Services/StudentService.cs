using PSchool.Models.Student;
using PSchool.Web.Models;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace PSchool.Web.Services
{
    public class StudentService
    {

        private readonly HttpClient _http;
        public StudentService(HttpClient http) => _http = http;

        public async Task<GeneralResponse<List<StudentModel>>> GetStudentsAsync(int id)
        {
            try
            {
                if (id > 0)
                {
                    var result = await _http.GetFromJsonAsync<GeneralResponse<List<StudentModel>>>($"api/Student/GetStudentByParentId?parentId={id}");
                    return result;

                }
                else
                {
                    var result = await _http.GetFromJsonAsync<GeneralResponse<List<StudentModel>>>("api/Student");

                    return result;
                }

            }
            catch (Exception ex)
            {

            }

            return new();
        }
        public async Task<StudentModel> GetStudentByIdAsync(int id)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<GeneralResponse<StudentModel>>($"api/Student/GetById?id={id}");

                return result.Data;

            }
            catch (Exception ex)
            {

            }

            return new();
        }

        public async Task<GeneralResponse<StudentModel>> CreateStudentAsync(CreateStudentModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/Student", model);

                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<StudentModel>>();
                return result;



            }
            catch (Exception ex)
            {

            }

            return new();
        }
        public async Task<GeneralResponse<StudentModel>> UpdateStudentAsync(StudentModel model)
        {
            try
            {
                var response = await _http.PutAsJsonAsync("api/Student", model);

                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<StudentModel>>();
                return result;

            }
            catch (Exception ex)
            {

            }

            return new();
        }

        public async Task<GeneralResponse<StudentModel>> DeleteStudentAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/Student?id={id}");
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<StudentModel>>();
                return result;

            }
            catch (Exception ex)
            {

            }

            return new();
        }


    }
}
