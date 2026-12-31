using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Repository
{
    public class GiftInfoOpLogRepo : GiftBaseRepository_Mongo<GiftInfoOpLog, long>
    {
        /// <summary>
        /// 操作日志列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID"></param>
        /// <returns></returns>
        public async Task<List<GiftInfoOpLog>> GetList(long mallID, long GID)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.GID == GID);
            return await GetListAsync(filter, sort: Sort.Descending("OperatorTime"));
        }
        
    }
}
