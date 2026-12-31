using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 物流明细仓储
    /// </summary>
    public class ExpressFollowRepository : ShoppingMallBaseRepository_Mongo<ExpressFollow, long>
    {
        /// <summary>
        /// 根据物流Id获取其对应的物流明细
        /// </summary>
        /// <param name="expressID">物流主Id</param>
        /// <returns></returns>
        public IEnumerable<ExpressFollow> GetListExpressFollow(long expressID)
        {
            return base.GetList(x => x.ExpressID == expressID && x.Status == Mallcoo.Lib.Enum.Status.Normal).OrderByDescending(x => x.FollowTime);
        }

        /// <summary>
        /// 根据物流单号获取其对应的物流基本信息（老版使用）
        /// </summary>
        /// <param name="companyCode">物流公司编码</param>
        /// <param name="expressNumber">物流单号</param>
        /// <returns></returns>
        public IEnumerable<ExpressFollow> GetListExpressFollow(string companyCode, string expressNumber) {
            return base.GetList(x => x.ExpressNumber == expressNumber && x.CompanyCode == companyCode).OrderByDescending(x => x.FollowTime);
        }
    }
}
