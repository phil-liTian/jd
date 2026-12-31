using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 微信发货信息录入任务
    /// </summary>
    public class WxUploadOrderInfoTaskRepository : ShoppingMallBaseRepository_Mongo<WxUploadOrderInfoTask, long>
    {
    }
}
