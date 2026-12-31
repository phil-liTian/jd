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
    /// 批量下单生成定制单任务
    /// </summary>
    public class CreateCustomOrderTaskRepository : ShoppingMallCustomBaseRep_Mongo<CreateCustomOrderTask, long>
    {
    }
}
