using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 商品码生成记录
    /// </summary>
    public class CustomBarCodeRecordRepository : ShoppingMallCustomBaseRep_Mongo<CustomBarCodeRecord, long>
    {
    }
}
