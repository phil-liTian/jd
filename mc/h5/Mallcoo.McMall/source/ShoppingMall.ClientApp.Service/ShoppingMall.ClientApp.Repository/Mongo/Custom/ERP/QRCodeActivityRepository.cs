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
    /// 私定二维码活动
    /// </summary>
    public class QRCodeActivityRepository : ShoppingMallCustomBaseRep_Mongo<QRCodeActivity, long>
    {

        public QRCodeActivity GetQRCodeActivity(long mallId)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(x => x.MallID == mallId && x.StartTime <= now && now < x.EndTime && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline);
            var project = Projection.Exclude(x => x.Status)
                .Exclude(x => x.Desc).Exclude(x => x.CreateTime).Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return Get(filter: filter, projection: project);
        }

    }
}
