using NugetApiModels.Models;
using System.Net.Http.Headers;

namespace MvcCoreApiEmpleadosRoutes.Services
{
    public class ServiceEmpleados
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;

        public ServiceEmpleados(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiEmpleados");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode == true)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await CallApiAsync<List<Empleado>>("api/empleados/");
        }

        public async Task<Empleado> FindEmpleadoAsync(int id)
        {

            return await CallApiAsync<Empleado>("api/empleados/" + id);
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            return await CallApiAsync<List<string>>("api/empleados/oficios");
        }

        public async Task<List<Empleado>> GetEmpleadosOficioAsync(string oficio)
        {
            return await CallApiAsync<List<Empleado>>("api/empleados/empleadosoficio/" + oficio);
        }

        public async Task<List<Empleado>> GetEmpleadosSalarioDepartamentoAsync(int salario, int iddep)
        {
            return await CallApiAsync<List<Empleado>>("api/empleados/EmpleadosSalarioDepartamento/" + salario + "/" + iddep);
        }
    }
}
