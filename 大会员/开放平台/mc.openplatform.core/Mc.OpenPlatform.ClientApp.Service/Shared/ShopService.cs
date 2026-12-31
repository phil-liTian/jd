using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Shared
{
    /// <summary>
    /// 商户服务
    /// </summary>
    public class ShopService
    {
        #region 初始化

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRepRedAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();

        #endregion

        #region 查询商户信息【返回部分字段】

        /// <summary>
        /// 查询商户信息【返回部分字段】 配合其他一起使用
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopCode">商户编号</param>
        /// <returns></returns>
        public Task<Mc.Mall.Entity.Shop> Get(long mallID, string shopCode)
        {
            return shopRepRedAsync.Get(mallID, shopCode);
        }

        #endregion

        #region 查询商户信息【返回部分字段】

        /// <summary>
        /// 查询商户信息【返回部分字段】 配合其他一起使用
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public Task<Mc.Mall.Entity.Shop> Get(long mallID, long shopID)
        {
            return shopRepRedAsync.Get(mallID, shopID);
        } 

        #endregion
    }
}
