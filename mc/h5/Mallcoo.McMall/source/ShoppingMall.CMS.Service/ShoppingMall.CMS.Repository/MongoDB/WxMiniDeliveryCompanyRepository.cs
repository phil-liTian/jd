using MongoDB.Driver;
using MongoDB.Driver.Linq;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 微信物流助手 物流公司信息
    /// </summary>
    public class WxMiniDeliveryCompanyRepository : ShoppingMallBaseRepository_Mongo<WxMiniDeliveryCompany, long>
    {
        /// <summary>
        /// 获取所有物流公司信息
        /// </summary>
        /// <returns></returns>
        public List<WxMiniDeliveryCompany> GetAll() {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.DeliveryID).Include(x => x.DeliveryName).Include(x => x.ServiceTypes);
            return GetList(filter, project);
        }
    }
}
