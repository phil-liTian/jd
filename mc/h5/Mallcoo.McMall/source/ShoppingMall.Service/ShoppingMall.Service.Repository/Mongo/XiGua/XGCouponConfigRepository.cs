using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.XiGua
{
    /// <summary>
    /// 西瓜券配置
    /// </summary>
    public class XGCouponConfigRepository : ShoppingMallBaseRepository_Mongo<XiGuaCouponConfig, long>
    {
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public XiGuaCouponConfig Get(long mallID)
        {
            return this.Get(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
