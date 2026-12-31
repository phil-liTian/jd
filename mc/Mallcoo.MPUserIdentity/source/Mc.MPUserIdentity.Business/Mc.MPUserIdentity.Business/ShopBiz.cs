
using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 商户业务逻辑层
    /// </summary>
    public class ShopBiz
    {
        #region 初始化

        /// <summary>
        /// 商户仓储
        /// </summary>
        ShopRepo shopRepo { get { return RepositoryContainer.Resolve<ShopRepo>(); } }

        #endregion

        /// <summary>
        /// 获取商户类型
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public string GetShopType(long shopID)
        {
            Mall.GeneralEntity.Shop shop = shopRepo.Get(shopID);
            if(shop == null)
            {
                return null;
            }

            return shop.ShopType.ToString();
        }
    }
}
