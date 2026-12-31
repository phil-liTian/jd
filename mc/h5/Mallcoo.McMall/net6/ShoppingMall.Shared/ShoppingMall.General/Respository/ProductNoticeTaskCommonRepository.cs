using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 商品相关消息提送任务
    /// </summary>
    public class ProductNoticeTaskCommonRepository : ShoppingMallBaseRepository_Mongo<ProductNoticeTask, long>
    {
    }
}
