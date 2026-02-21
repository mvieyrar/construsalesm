using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class VendedorServiceWS : IVendedorService
    {
        //public string baseUrl = "https://localhost:7153/api/Vendedores"; // Para pruebas locales
        public string baseUrl = "http://construsalesapi.somee.com/api/Vendedores"; 

        // Create
        public async Task<int> SaveVendedorAsync(Models.VendedorModel vendedor)
        {
            try
            {
                // Lógica para guardar un nuevo vendedor utilizando una API REST
                var client = new HttpClient();                
                var url = baseUrl;
                var jsonContent = JsonSerializer.Serialize(vendedor);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    var createdVendedor = JsonSerializer.Deserialize<Models.VendedorModel>(responseData);
                    return createdVendedor.ven_id; // Retorna el ID del vendedor creado
                }
                else
                {
                    return 0; // Retorna 0 en caso de error
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al guardar vendedor: {ex.Message}");
                return 0; // Retorna 0 en caso de error
            }
        }

        // Read
        public async Task<List<Models.VendedorModel>> GetVendedoresAsync()
        {
            try
            {
                // Lógica para obtener la lista de vendedores desde una API REST
                var client = new HttpClient();                
                var url = baseUrl;
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await client.SendAsync(request);
                var responseData = await response.Content.ReadAsStringAsync();
                if (responseData != null)
                {
                    var vendedores = JsonSerializer.Deserialize<List<Models.VendedorModel>>(responseData);
                    return vendedores;
                }
                else
                {
                    return new List<Models.VendedorModel>();
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al obtener vendedores: {ex.Message}");
                return new List<Models.VendedorModel>(); // Retorna una lista vacía en caso de error
            }
        }

        public async Task<Models.VendedorModel> GetVendedorByIdAsync(int ven_id)
        {
            try
            {
                // Lógica para obtener un vendedor por su ID desde una API REST
                var client = new HttpClient();                
                var url = $"{baseUrl}/{ven_id}";
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await client.SendAsync(request);
                var responseData = await response.Content.ReadAsStringAsync();
                if (responseData != null)
                {
                    var vendedor = JsonSerializer.Deserialize<Models.VendedorModel>(responseData);
                    return vendedor;
                }
                else
                {
                    return new Models.VendedorModel(); // Retorna un vendedor vacío si no se pudo obtener el vendedor
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al obtener vendedor por ID: {ex.Message}");
                return new Models.VendedorModel(); // Retorna un vendedor vacio en caso de error
            }
        }

        // Update
        public async Task UpdateVendedorAsync(Models.VendedorModel vendedor)
        {
            try
            {
                // Lógica para actualizar un vendedor utilizando una API REST
                var client = new HttpClient();                
                var url = $"{baseUrl}/{vendedor.ven_id}";
                var jsonContent = JsonSerializer.Serialize(vendedor);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await client.PutAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error al actualizar vendedor: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al actualizar vendedor: {ex.Message}");
            }
        }

        // Delete 
        public async Task DeleteVendedorAsync(int ven_id)
        {
            try
            {
                // Lógica para eliminar un vendedor utilizando una API REST
                var client = new HttpClient();                
                var url = $"{baseUrl}/{ven_id}";
                var response = await client.DeleteAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error al eliminar vendedor: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al eliminar vendedor: {ex.Message}");
            }
        }
    }
}
