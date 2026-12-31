using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using System;
using ShoppingMallService.Business;
using Mallcoo.Transfer.Protocol;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 分佣中心 相关Service
    /// </summary>
    public class TransferService
    {
        #region GetInstance
        private static Lazy<TransferService> _lazy = new Lazy<TransferService>(() => { return new TransferService(); });
        public static TransferService GetInstance
        {
            get { return _lazy.Value; }
        }
        private TransferService() { }
        #endregion

        #region 分销佣金提现回调
        /// <summary>
        /// 分销佣金提现回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CodeEnum> WithDrawCallBack(WithDrawSuccessNotifyParam request)
        {
            return DistributionBusiness.GetInstance.WithDrawCallBack(request);
        }

        #endregion
        
    }
}
