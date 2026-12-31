using ShoppingMall.Entity;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 京东海库创建发货单任务表
    /// </summary>
    public class JDHKCreateDeliveryTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKCreateDeliveryTask, string>
    {
    }
}
