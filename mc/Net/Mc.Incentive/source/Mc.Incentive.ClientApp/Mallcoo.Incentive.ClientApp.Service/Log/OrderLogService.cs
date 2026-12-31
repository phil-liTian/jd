using System;
using System.Threading.Tasks;
using Mallcoo.Incentive.ClientApp.Repository;
using Mc.Incentive.ClientApp.Repository.Log;
using Mc.Incentive.Entity.Other;

namespace Mc.Incentive.ClientApp.Service.Log
{
    /// <summary>
    /// 订单日志 Service
    /// </summary>
    public class OrderLogService
    {
        #region 仓储实例化
        /// <summary>
        /// 订单日志-异步仓储
        /// </summary>
        private static OrderLogRepositoryAsync logRepAsync
        {
            get { return RepositoryContainer.Resolve<OrderLogRepositoryAsync>(); }
        }
        #endregion

        #region GetInstance

        private static readonly Lazy<OrderLogService> _Lazy = new Lazy<OrderLogService>(() => { return new OrderLogService(); });

        public static OrderLogService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private OrderLogService()
        {
        }

        #endregion GetInstance

        public async Task AddLog(long mid, string orderNumber, string info)
        {
            OrderLog logModel = new OrderLog()
            {
                MallID = mid,
                CreateTime = DateTime.Now,
                OrderNumber = orderNumber,
                Info = info
            };
            await logRepAsync.InsertLog(logModel);
        }

        public async Task AddLog(OrderLog entity)
        {
            if (entity == null)
            {
                return;
            }
            await logRepAsync.InsertLog(entity);
        }
    }
}
