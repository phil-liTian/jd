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
    /// 退款 记录表
    /// </summary>
    public class ReturnOrderRecordRepository : ShoppingMallBaseRepository_Mongo<ReturnOrderRecord, string>
    {
    }
}
