using ConstrusalesM.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly SQLiteAsyncConnection _database;
        public EmpresaService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<EmpresaModel>().Wait();
        }

        // Create
        public async Task<int> SaveEmpresaAsync(EmpresaModel empresaModel)
        {
            await _database.InsertAsync(empresaModel);
            return empresaModel.emp_id;
        }

        // Read
        public async Task<List<Models.EmpresaModel>> GetEmpresasAsync()
        {
            // Lógica para obtener la lista de empresas desde la base de datos
            return await _database.Table<EmpresaModel>()
                .OrderByDescending(p => p.emp_id)
                .ToListAsync();
        }

        public async Task<Models.EmpresaModel> GetEmpresaByIdAsync(int emp_id)
        {
            // Lógica para obtener una empresa por su ID desde la base de datos
            return await _database.Table<EmpresaModel>()
                .Where(e => e.emp_id == emp_id)
                .FirstOrDefaultAsync();
        }

        // Update
        public async Task UpdateEmpresaAsync(EmpresaModel empresaModel)
        {
            await _database.UpdateAsync(empresaModel);
        }

        // Delete 
        public async Task DeleteEmpresaAsync(int emp_id)
        {
            await _database.DeleteAsync<EmpresaModel>(emp_id);
        }

    }
}
