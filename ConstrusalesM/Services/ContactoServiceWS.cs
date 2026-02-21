using ConstrusalesM.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class ContactoServiceWS : IContactoService
    {
        //public string baseUrl = "https://localhost:7153/api/Contactos"; // Para pruebas locales
        public string baseUrl = "http://construsalesapi.somee.com/api/Contactos";

        // Create
        public async Task<int> SaveContactoAsync(ContactoModel contactoModel)
        {            
            // Logica para guardar un nuevo contacto utilizando una API REST
            var client = new HttpClient();            
            var url = baseUrl;
            var jsonContent = JsonSerializer.Serialize(contactoModel);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                var createdContacto = JsonSerializer.Deserialize<ContactoModel>(responseData);
                return createdContacto.con_id; // Retorna el ID del contacto creado
            }
            else
            {                
                return 0; // Retorna 0 en caso de error
            }

        }

        // Read
        public async Task<List<Models.ContactoModel>> GetContactosAsync()
        {
            try
            {
                /// Lógica para obtener la lista de contactos desde una API REST
                var client = new HttpClient();                
                var url = baseUrl;
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await client.SendAsync(request);
                var responseData = await response.Content.ReadAsStringAsync();
                if (responseData != null)
                {
                    var contactos = JsonSerializer.Deserialize<List<ContactoModel>>(responseData);
                    return contactos;
                }
                else
                {
                    return new List<ContactoModel>();
                }
            }
            catch (Exception ex)
            {
                // Manejo de la excepción, por ejemplo, registrando el error o mostrando un mensaje al usuario
                Console.WriteLine($"Error al obtener contactos: {ex.Message}");
                // Retornar una lista vacía
                return new List<ContactoModel>();
            }
        }

        public async Task<Models.ContactoModel> GetContactoByIdAsync(int con_id)
        {            
            // Lógica para obtener un contacto por su ID desde una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{con_id}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var response = await client.SendAsync(request);
            var responseData = await response.Content.ReadAsStringAsync();
            if (responseData != null)
            {
                var contacto = JsonSerializer.Deserialize<ContactoModel>(responseData);
                return contacto;
            }
            return new Models.ContactoModel();  // Retornar un nuevo objeto ContactoModel si no se pudo obtener el contacto por ID
        }

        // Update
        public async Task UpdateContactoAsync(ContactoModel contactoModel)
        {            
            // Lógica para actualizar un contacto utilizando una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{contactoModel.con_id}";
            var jsonContent = JsonSerializer.Serialize(contactoModel);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
        }

        // Delete 
        public async Task DeleteContactoAsync(int con_id)
        {            
            // Lógica para eliminar un contacto utilizando una API REST
            var client = new HttpClient();            
            var url = $"{baseUrl}/{con_id}";
            var response = await client.DeleteAsync(url);
        }

    }
}
