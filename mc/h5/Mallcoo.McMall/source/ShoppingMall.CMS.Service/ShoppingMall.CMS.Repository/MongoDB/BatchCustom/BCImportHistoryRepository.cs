using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.BatchCustom
{
    /// <summary>
    /// 导入记录
    /// </summary>
    public class BCImportHistoryRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomImportHistory, long>
    {
    }
}
