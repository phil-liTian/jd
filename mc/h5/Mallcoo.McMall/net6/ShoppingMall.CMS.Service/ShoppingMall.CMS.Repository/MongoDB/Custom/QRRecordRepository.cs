using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 二维码 分配与领取记录
    /// </summary>
    public class QRRecordRepository : ShoppingMallCustomBaseRep_Mongo<QRRecord, long>
    {
    }
}
