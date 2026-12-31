using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.BFC
{
    public class BFCReceiveFYHAwardLogRepo :CustomBaseRepository_Mongo<BFCReceiveFYHAwardLog, long>
    {
        public async Task<BFCReceiveFYHAwardLog> GetLogByCode(long mallId, long UID,string CardCode)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && o.UID == UID && o.CardCode == CardCode && o.IsSuccess==true));
        }
    }
}
