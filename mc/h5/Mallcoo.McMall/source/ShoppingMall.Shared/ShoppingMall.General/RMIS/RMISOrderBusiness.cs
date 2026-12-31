using ShoppingMall.Entity;
using ShoppingMall.Entity.RMIS;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General
{
    /// <summary>
    /// 昂捷订单相关
    /// </summary>
    public class RMISOrderBusiness
    {
        #region GetInstance
        private static Lazy<RMISOrderBusiness> _lazy = new Lazy<RMISOrderBusiness>(() => { return new RMISOrderBusiness(); });
        public static RMISOrderBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private RMISOrderBusiness()
        {
            
        }
        #endregion

        #region 仓储
        RMISInOutStoreTaskRepository rmisInOutStoreTaskRep => RepositoryContainer.Resolve<RMISInOutStoreTaskRepository>();
        #endregion

        /// <summary>
        /// 添加出库入库任务
        /// </summary>
        /// <param name="order"></param>
        public void AddRMISInOutStoreTask(Order order) 
        {
            if (order.DeliverType == DeliverType.StorePickup && order.ProductSource3TP == ProductSource3TP.RMIS)
            {
                //昂捷入库任务
                rmisInOutStoreTaskRep.Insert(new RMISInOutStoreTask()
                {
                    MallID = order.MallID,
                    OrderID = order.ID,
                    OrderNo = order.OrderNo,
                    ExecuteTime = DateTime.Now.AddMinutes(2),//10秒后执行 
                    Creator = "后台任务",
                    CreatorID = 0,
                    Updator = "后台任务",
                    UpdatorID = 0,
                });
            }
        }
    }
}
