using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 商场信息-异步仓储
    /// </summary>
    public class MallRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Mall.Entity.Mall, long>
    {
        /// <summary>
        /// 获取商场名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<string> GetByMallName(long mallID)
        {
            var mall = await this.GetAsync(p => p.ID == mallID, x => new { x.Name });
            return (mall == null ? null : mall.Name);
        }
    }
}
