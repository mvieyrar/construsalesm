using ConstrusalesM.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class ContactoService : IContactoService
    {
        private readonly SQLiteAsyncConnection _database;
        public ContactoService(string dbPath) {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ContactoModel>().Wait();
        }

        // Create
        public async Task<int> SaveContactoAsync(ContactoModel contactoModel)
        {
            await _database.InsertAsync(contactoModel);
            return contactoModel.con_id;
        }

        // Read
        public async Task<List<Models.ContactoModel>> GetContactosAsync()
        {
            // Lógica para obtener la lista de contactos desde la base de datos
            return await _database.Table<ContactoModel>()
                .OrderByDescending(p => p.con_id)
                .ToListAsync();
        }

        public async Task<Models.ContactoModel> GetContactoByIdAsync(int con_id)
        {
            // Lógica para obtener un contacto por su ID desde la base de datos
            return await _database.Table<ContactoModel>()
                .Where(c => c.con_id == con_id)
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task UpdateContactoAsync(ContactoModel contactoModel)
        {
            await _database.UpdateAsync(contactoModel);
        }

        // Delete 
        public async Task DeleteContactoAsync(int con_id)
        {
            await _database.DeleteAsync<ContactoModel>(con_id);
        }
        
    }
}
