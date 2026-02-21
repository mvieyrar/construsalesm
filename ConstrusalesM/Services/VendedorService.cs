using ConstrusalesM.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class VendedorService : IVendedorService
    {
        private readonly SQLiteAsyncConnection _database;

        public VendedorService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<VendedorModel>().Wait();
        }

        // Create
        public async Task<int> SaveVendedorAsync(VendedorModel vendedor)
        {
            await _database.InsertAsync(vendedor);
            return vendedor.ven_id;
        }

        // Read
        public async Task<List<Models.VendedorModel>> GetVendedoresAsync()
        {
            // Lógica para obtener la lista de vendedores
            return await _database.Table<VendedorModel>()
                .OrderByDescending(p => p.ven_id)
                .ToListAsync();
        }

        public async Task<Models.VendedorModel> GetVendedorByIdAsync(int ven_id)
        {
            // Lógica para obtener un vendedor por su ID            
            return await _database.Table<VendedorModel>()
                .Where(v => v.ven_id == ven_id)
                .FirstOrDefaultAsync();
        }              

        // Update
        public async Task UpdateVendedorAsync(VendedorModel vendedor)
        {
            await _database.UpdateAsync(vendedor);            
        }

        // Delete 
        public async Task DeleteVendedorAsync(int ven_id)
        {
            await _database.DeleteAsync<VendedorModel>(ven_id);            
        }
    }
}
