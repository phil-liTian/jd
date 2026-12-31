using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Task;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity;

namespace ShoppingMall.Service
{
    public class CouponOrderThawTaskService
    {

        #region GetInstance
        private static Lazy<CouponOrderThawTaskService> _lazy = new Lazy<CouponOrderThawTaskService>(() => { return new CouponOrderThawTaskService(); });
        public static CouponOrderThawTaskService GetInstance => _lazy.Value;
        private CouponOrderThawTaskService() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 券解冻任务
        /// </summary>
        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();


        #endregion

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void InsertTask(long mallID, long orderID, OrderExpand orderExpand)
        {
            var executeTime = orderExpand.ThawType == Enum.ThawTypeEnum.OrderComplete ? DateTime.Now.AddDays(orderExpand.ThawDelayDays) : DateTime.Now.AddMinutes(5);
            couponOrderThawTaskRep.InsertTask(mallID, orderID, executeTime, orderExpand.ThawType);
        }
    }
}
