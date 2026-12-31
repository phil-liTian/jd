using MongoDB.Driver;
using MongoDB.Driver.Linq;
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
    /// 商场配置
    /// </summary>
    public class MallConfigRepository : ShoppingMallBaseRepository_Mongo<MallConfig, long>
    {
        /// <summary>
        /// 获取指定商场是否使用公共库
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public bool IsUsePCLByMallID(long mallID)
        {
            MallConfig mallConfig = Get(x => x.MallID == mallID);
            bool isUsePCL = mallConfig != null ? mallConfig.IsUsePCL : false;
            return isUsePCL;
        }

        /// <summary>
        /// 获取MallConfig对象
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <returns></returns>
        public MallConfig GetByMallID(long mid) {
            return base.Get(x => x.MallID == mid);
        }
    }
}
