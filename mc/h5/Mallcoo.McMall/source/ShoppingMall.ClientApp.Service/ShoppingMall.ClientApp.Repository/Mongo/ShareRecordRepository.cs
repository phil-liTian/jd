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
    /// 商品分享记录
    /// </summary>
    public class ShareRecordRepository : ShoppingMallBaseRepository_Mongo<ShareRecord, long>
    {
    }
}
