
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.Mall.Entity;
using System.Drawing.Printing;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class InternationalMobileCodeRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.InternationalMobileCode, long>
    {
        public async Task<List<InternationalMobileCode>> GetAll()
        {
            return await GetListAsync(null, null, Sort.Descending(x => x.Order));
        }


    }
}
