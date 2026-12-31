using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 电子券 订单 解冻任务
    /// </summary>
    public class CouponOrderThawTaskRepository : ShoppingMallBaseRepository_Mongo<CouponOrderThawTask, long>
    {

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void InsertTask(long mallID, long orderID, DateTime? executeTime, ThawTypeEnum thawType = ThawTypeEnum.CouponVerify)
        {
            if (!executeTime.HasValue) { executeTime = DateTime.Now; }
            var entity = new CouponOrderThawTask();
            entity.ExecuteTime = executeTime.Value;
            entity.MallID = mallID;
            entity.OrderID = orderID;
            entity.ThawType = thawType;
            this.Insert(entity);
        }
    }
}
