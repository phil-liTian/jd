using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP
{
    /// <summary>
    /// 私定二维码活动Item
    /// </summary>
    public class QRCodeActivityItemRepository : ShoppingMallCustomBaseRep_Mongo<QRCodeActivityItem, long>
    {
        /// <summary>
        /// 获取私定二维码活动 券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public QRCodeActivityItem GetQRCodeActivityItem(long mallId, long actID)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.QRCodeActivityID == actID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Exclude(x => x.Status)
                .Exclude(x => x.CreateTime).Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return this.Get(filter: filter, projection: project);
        }
    }
}
