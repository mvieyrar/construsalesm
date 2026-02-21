using ConstrusalesM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public interface IEmpresaService
    {
        public Task<int> SaveEmpresaAsync(EmpresaModel empresaModel);

        public Task<List<Models.EmpresaModel>> GetEmpresasAsync();

        public Task<Models.EmpresaModel> GetEmpresaByIdAsync(int emp_id);

        public Task UpdateEmpresaAsync(EmpresaModel empresaModel);

        public Task DeleteEmpresaAsync(int emp_id);
    }
}
