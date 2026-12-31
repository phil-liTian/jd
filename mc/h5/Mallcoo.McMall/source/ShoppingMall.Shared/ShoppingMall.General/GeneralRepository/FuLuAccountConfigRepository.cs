using MongoDB.Driver;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    /// <summary>
    /// 福禄账号配置
    /// </summary>
    public class FuluAccountConfigRepository : ShoppingMallBaseRepository_Mongo<FuluAccountConfig, long>
    {

        /// <summary>
        /// 获取配置（如果mallID为0则表示获取的是公共层配置）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public FuluAccountConfig GetByMallId(long mallId) {
            var filter = Filter.Where(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.AppID).Include(x => x.MallID).Include(x => x.AppSecret).Include(x => x.ShopSecret).Include(x => x.Url);
            return Get(filter, project);
        }
    }
}
