using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 发券任务表
    /// </summary>
    public class SendCouponTaskRepository : ShoppingMallBaseRepository_Mongo<SendCouponTask,string>
    {
        /// <summary>
        /// 获取正在发券或发券失败的任务
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public SendCouponTask GetSendingTaskByPID(long pid)
        {
            return base.Get(x => x.PIDList.Contains(pid) && x.IsSuccess == false && x.ExcuteCount<2);

        }
    }
}
