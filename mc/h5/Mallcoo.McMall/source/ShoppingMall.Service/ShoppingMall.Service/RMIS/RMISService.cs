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
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMallService.Business.MallShop;
using ShoppingMall.Entity.Other;
using ShoppingMallService.Business.Task;

namespace ShoppingMall.Service
{
    /// <summary>
    /// RMISService 相关Service
    /// </summary>
    public class RMISService
    {
        #region GetInstance
        private static Lazy<RMISService> _lazy = new Lazy<RMISService>(() => { return new RMISService(); });
        public static RMISService GetInstance
        {
            get { return _lazy.Value; }
        }
        private RMISService() { }
        #endregion

        #region 昂捷商品扫描 - Hangfire轮询任务

        /// <summary>
        /// 昂捷商品扫描 - Hangfire轮询任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ScanRMISProduct()
        {
            return RMISBusiness.GetInstance.ScanRMISProduct();
        }

        #endregion

      

      
    }
}
