using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 价格规格-异步仓储
    /// </summary>
    public class PriceSpecRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<PriceSpec, long>
    {
        /// <summary>
        /// 获取价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<PriceSpec> GetByID(long mallID, long ID)
        {
            return await GetAsync(A => A.MallID == mallID && A.ID == ID);
        }
    }
}
