using ConstrusalesM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class EmpresaServiceWS : IEmpresaService
    {
        //public string baseUrl = "https://localhost:7153/api/Empresas"; // Para pruebas locales
        public string baseUrl = "http://construsalesapi.somee.com/api/Empresas";
        
        // Create
        public async Task<int> SaveEmpresaAsync(EmpresaModel empresaModel)
        {
            try
            {
                // Lógica para guardar una nueva empresa utilizando una API REST
                var client = new HttpClient();                
                var url = baseUrl;
                var jsonContent = JsonSerializer.Serialize(empresaModel);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    var createdEmpresa = JsonSerializer.Deserialize<EmpresaModel>(responseData);
                    return createdEmpresa.emp_id; // Retorna el ID de la empresa creada
                }
                else
                {
                    return 0; // Retorna 0 en caso de error
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al guardar empresa: {ex.Message}");
                return 0; // Retorna 0 en caso de error
            }
        }

        // Read
        public async Task<List<Models.EmpresaModel>> GetEmpresasAsync()
        {
            try
            {
                // Lógica para obtener la lista de empresas desde una API REST
                var client = new HttpClient();                
                var url = baseUrl;
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await client.SendAsync(request);
                var responseData = await response.Content.ReadAsStringAsync();
                if (responseData != null)
                {
                    var empresas = JsonSerializer.Deserialize<List<EmpresaModel>>(responseData);
                    return empresas;
                }
                else
                {
                    return new List<EmpresaModel>();   // Retornar una lista vacía si no se pudieron obtener las empresas
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al obtener empresas: {ex.Message}");
                // Retornar una lista vacía
                return new List<EmpresaModel>();
            }
        }

        public async Task<Models.EmpresaModel> GetEmpresaByIdAsync(int emp_id)
        {
            // Lógica para obtener una empresa por su ID desde una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{emp_id}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var response = await client.SendAsync(request);
            var responseData = await response.Content.ReadAsStringAsync();
            if (responseData != null)
            {
                var empresa = JsonSerializer.Deserialize<EmpresaModel>(responseData);
                return empresa;
            }
            return new EmpresaModel();  // Retornar un objeto vacío si no se pudo obtener la empresa
        }

        // Update
        public async Task UpdateEmpresaAsync(EmpresaModel empresaModel)
        {
            // Lógica para actualizar una empresa utilizando una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{empresaModel.emp_id}";
            var jsonContent = JsonSerializer.Serialize(empresaModel);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            await client.PutAsync(url, content);
        }
        
        // Delete 
        public async Task DeleteEmpresaAsync(int emp_id)
        {
            // Lógica para eliminar una empresa por su ID utilizando una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{emp_id}";
            var request = new HttpRequestMessage(HttpMethod.Delete, url);
            await client.SendAsync(request);
        }
        
    }
}
