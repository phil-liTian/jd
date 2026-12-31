using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 第三方接口配置信息表
    /// </summary>
    public class DeductInventoryConfigRepository : ShoppingMallBaseRepository_Mongo<DeductInventoryConfig, long>
    {
        /// <summary>
        /// 获取该商场中指定商户的第三方接口配置信息
        /// </summary>
        /// <param name="mid">商场id</param>
        /// <returns></returns>
        public List<DeductInventoryConfig> GetListByMid(long mid)
        {
            return base.GetList(x => x.MallID == mid);
        }
    }
}
