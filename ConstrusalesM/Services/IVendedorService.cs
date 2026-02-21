using ConstrusalesM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public interface IVendedorService
    {
        public Task<int> SaveVendedorAsync(VendedorModel vendedor);

        public Task<List<Models.VendedorModel>> GetVendedoresAsync();

        public Task<Models.VendedorModel> GetVendedorByIdAsync(int ven_id);

        public Task UpdateVendedorAsync(VendedorModel vendedor);

        public Task DeleteVendedorAsync(int ven_id);
    }
}
