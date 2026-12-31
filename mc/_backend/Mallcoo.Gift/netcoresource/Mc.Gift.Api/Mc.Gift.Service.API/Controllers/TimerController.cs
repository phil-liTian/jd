using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.Service.API.Job;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.Service.API.Controllers
{
    /// <summary>
    /// 定时程序
    /// </summary>

    public class TimerController : BaseApiController
    {
        /// <summary>
        /// 支付订单过期服务
        /// </summary>
        /// <returns></returns>
        private GiftOrderExpiredJob _giftOrderExpiredJob;
        private LimitStockCountJob _limitStockCountJob;
        private ReissuedCouponJob _reissuedCouponJob;
        private ReturnStockJob _returnStockJob;
        private ExchangeTimeoutJob _exchangeTimeoutJob;
        private ReminderStockJob _reminderStockJob;
        private GiftMangerService _giftMangerService;
        private ShopRelationService _shopRelationService;

        public TimerController(GiftOrderExpiredJob giftOrderExpiredJob,
            LimitStockCountJob limitStockCountJob, 
            ReissuedCouponJob reissuedCouponJob,
            ReturnStockJob returnStockJob,
            ExchangeTimeoutJob exchangeTimeoutJob,
            ReminderStockJob reminderStockJob, GiftMangerService giftMangerService, ShopRelationService shopRelationService)
        {
            this._giftOrderExpiredJob = giftOrderExpiredJob;
            this._limitStockCountJob = limitStockCountJob;
            this._reissuedCouponJob = reissuedCouponJob;
            this._returnStockJob = returnStockJob; 
            this._exchangeTimeoutJob = exchangeTimeoutJob;
            this._reminderStockJob = reminderStockJob;
            this._giftMangerService = giftMangerService;
            this._shopRelationService = shopRelationService;
        }
        [HttpPost]
        public ResponseModel GiftOrderExpiredJob()
        {
            var _ = Task.Run(async () =>
            {
                await _giftOrderExpiredJob.Execute();
            });
            return new ResponseModel();
        }

        /// <summary>
        /// 库存限制
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel LimitStockCountJob()
        {
            var _ = Task.Run(async () =>
            {
                await _limitStockCountJob.Execute();
            });
            return new ResponseModel();
        }

        /// <summary>
        /// 补发券服务
        /// </summary>
        /// <returns></returns>
      
        [HttpPost]
        public ResponseModel ReissuedCouponJob() 
        {
            var _ = Task.Run(async () =>
            {
                await _reissuedCouponJob.Execute();
            });
            return new ResponseModel();
        }
        /// <summary>
        /// 退库存
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpPost]
        public ResponseModel ReturnStockJob() {
            var _ = Task.Run(async () =>
            {
                await _returnStockJob.Execute();
            });
            return new ResponseModel();
        }
        /// <summary>
        ///  礼品兑礼增减积分超时,退积分服务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ExchangeTimeoutJob() 
        {
            var _ = Task.Run(async () =>
            {
                await _exchangeTimeoutJob.Execute();
            });
            return new ResponseModel();
        }
        /// <summary>
        /// 库存提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ReminderStockJob() 
        {
            var _ = Task.Run(async () =>
            {
                await _reminderStockJob.Execute();
            });
            return new ResponseModel();
        }

        #region  退款
        /// <summary>
        /// 随机退JOb
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        public ResponseModel AutomaticRefundJob()
        {
            return _giftMangerService.AutomaticRefundJob();
        }
        #endregion

        #region
        /// <summary>
        /// 更新商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ShopJob()
        {
            return _shopRelationService.shopJob(new Raven.Rpc.IContractModel.RequestModel());
        }
        #endregion

        #region 
        /// <summary>
        /// 执行退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ExecuteRefundJob() {
            return await _giftMangerService.ExecuteRefundJob();
        }
        #endregion
    }
}
