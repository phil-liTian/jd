using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class PayParkFeeModel
    {
        /// <summary>
        /// 结果
        /// </summary>
        public string result { get; set; }
    }

    public class GetPayParkFeeRequest : RequestModel,ISearchKey
    {
        public string OrderTradeNo { get; set; }

        public double OrderPrice { get; set; }

        public string PaymentPlatformTradeNo { get; set; }

        public int PayType { get; set; }

        public string GetSearchKey()
        {
            return OrderTradeNo;
        }
    }

    public class GetPayParkFeeResponse : ResponseModel<PayParkFeeModel>
    {

    }



    public class PayParkFeeModelV2
    {
        public long OrderID { get; set; }

        public string PayOrderId { get; set; }
    }

    public class PayParkFeeRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public long UID { get; set; }

        public string OpenId { get; set; }

        public string CardNo { get; set; }

        public string Mobile { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string CouponID { get; set; }

        public string CouponName { get; set; }

        public bool IsUseBonus { get; set; }

        public bool IsUseMallAllowance { get; set; }

        public bool IsUseVipRights { get; set; }

        public bool IsUseOtherRights { get; set; }

        public int PayType { get; set; }

        public long OrderID { get; set; }

        public string ReturnUrl { get; set; }

        public double ChooseBonus { get; set; }
		
		public string otherCouponCodes { get; set; }

        public double otherCouponValue { get; set; }

        public int FreeMinutes { get; set; }

        public double FreeAmount { get; set; }

        public double OrderPrice { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class PayParkFeeResponse : ResponseModel<PayParkFeeModelV2>
    {

    }
}
