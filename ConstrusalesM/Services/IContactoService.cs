using ConstrusalesM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstrusalesM.Services
{
    public interface IContactoService
    {
        public Task<int> SaveContactoAsync(ContactoModel contactoModel);

        public Task<List<Models.ContactoModel>> GetContactosAsync();

        public Task<Models.ContactoModel> GetContactoByIdAsync(int con_id);

        public Task UpdateContactoAsync(ContactoModel contactoModel);

        public Task DeleteContactoAsync(int con_id);

    }
}
