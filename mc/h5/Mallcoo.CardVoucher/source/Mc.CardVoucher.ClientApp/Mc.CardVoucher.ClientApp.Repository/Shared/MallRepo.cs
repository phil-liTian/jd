using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Repository.Shared
{
    /// <summary>
    /// 商场(MallSPBaseRepository_Mongo)
    /// </summary>
    public class MallRepo : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.Mall, long>
    {
        /// <summary>
        /// 根据ID获取指定商场基础信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Mc.Mall.Entity.Mall> GetBaseInfoById(long id)
        {
            var item = await base.GetAsync(x => x.ID == id, m => new { m.ID, m.Name });
            return item;
        }
    }
}
