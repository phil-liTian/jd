using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Service.Repository;
using System;
using ShoppingMall.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMallService.Business;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 京东开普勒 相关Service
    /// </summary>
    public class JDCPTService
    {
        #region GetInstance
        private static Lazy<JDCPTService> _lazy = new Lazy<JDCPTService>(() => { return new JDCPTService(); });
        public static JDCPTService GetInstance
        {
            get { return _lazy.Value; }
        }
        private JDCPTService() { }
        #endregion

        #region 开普勒商品库存校验

        /// <summary>
        /// 开普勒商品库存校验
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        public async Task<ResponseModel> StockVerify(string taskId)
        {
            return await JDCPTBusiness.GetInstance.StockVerify(taskId);
        }

        #endregion
    }
}
