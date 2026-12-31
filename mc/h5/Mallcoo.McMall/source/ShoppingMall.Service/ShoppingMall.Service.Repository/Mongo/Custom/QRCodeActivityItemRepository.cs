using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.Custom
{
    /// <summary>
    /// 私定二维码活动Item
    /// </summary>
    public class QRCodeActivityItemRepository : ShoppingMallCustomBaseRep_Mongo<QRCodeActivityItem, long>
    {
    }
}
