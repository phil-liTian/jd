using Mc.HF.ContractModels;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThirdPartyOrder
{
    /// <summary>
    /// 第三方订单创建
    /// </summary>
    public class ThirdOrderCreateService
    {
        #region GetInstance
        private static Lazy<ThirdOrderCreateService> _instance = new Lazy<ThirdOrderCreateService>(() => new ThirdOrderCreateService());
        public static ThirdOrderCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        #endregion


        /// <summary>
        /// 第三方订单创建
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> CreateOrder(int source3TP)
        {
            ProductSource3TP productSource3TP = (ProductSource3TP)source3TP;
            var task = ThirdPartyOrderBuyTaskRep.GetOneTask(productSource3TP);
            if (task == null)
            {
                return JobResponse<string>.Ok("暂无执行任务");
            }
            ThirdOrderCreateAbstract service = ThirdOrderCreateFactory.GetInstance.GetService(productSource3TP);
            if (service == null)
            {
                return JobResponse<string>.Bad("未匹配到服务");
            }
            return await service.CreateOrder(task);
        }
    }
}
