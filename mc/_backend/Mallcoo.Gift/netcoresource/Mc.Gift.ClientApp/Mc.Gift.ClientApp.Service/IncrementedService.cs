using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.ClientApp.Repository;
using Mc.Mall.Enum;

namespace Mc.Gift.ClientApp.Service
{
    public class IncrementedService
    {
        private AutoIncrementedRepo _autoIncrementedRepo;

        public IncrementedService(AutoIncrementedRepo autoIncrementedRepo) {
            this._autoIncrementedRepo = autoIncrementedRepo;
        }

        /// <summary>
        /// 获取订单交易号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOrderTradeNo(long mid, PayType payType = PayType.NoSelect)
        {
            var no = await _autoIncrementedRepo.GetSerialNumberWidthMallID("GiftOrder", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}", "tde_gto", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取订单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOrderNo(long mid)
        {
            var no = await _autoIncrementedRepo.GetSerialNumberWidthMallID("GiftOrder", "OrderNo", mid);
            return string.Format("{0}{1}{2}", "gto", FormatDateTime(DateTime.Now), no);
        }


        /// <summary>
        /// 获取退单流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetRefundNo(long mid)
        {
            var no = await _autoIncrementedRepo.GetSerialNumberWidthMallID("GiftRefundOrder", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "refund_gto", FormatDateTime(DateTime.Now), no);
        }
        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return value.ToString("X");
        }

        /// <summary>
        /// 获取自增ID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<long> GetIncrementedNo(long mid,string collention= "HXXJQ", string field = "IncrementedNo")
        {
            return await _autoIncrementedRepo.GetAutoIncrementedNo(collention, field, mid);
        }

        /// <summary>
        /// 获取订单项流水号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<string> GetOrderItemNo(long mid)
        {
            var no = await _autoIncrementedRepo.GetSerialNumberWidthMallID("GiftOrderItem", "OrderItemNo", mid);
            return string.Format("{0}{1}{2}", "gto_item", FormatDateTime(DateTime.Now), no);
        }
    }
}
