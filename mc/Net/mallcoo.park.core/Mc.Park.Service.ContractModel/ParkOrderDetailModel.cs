using Mc.Park.DiscountService.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ParkOrderDetailModel
    {
        /// <summary>
        /// add by wulefu 2018-04-26
        /// </summary>
        public long ID { get; set; }
        public long ParkID { get; set; }

        public string ParkName { get; set; }

        public string ParkTel { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string EntryTime { get; set; }

        public string PayTime { get; set; }

        public string ParkingMinutes { get; set; }

        public string MemberRights { get; set; }

        public string ThirdPrivilegeDescribe { get; set; }

        public string ThirdPrivileges { get; set; }

        public string BonusOffset { get; set; }

        public double CouponAmountOffset { get; set; }

        public double MallAllowanceAmount { get; set; }

        public int OrderPayStatus { get; set; }

        public bool OrderStatus { get; set; }

        public double DelayTime { get; set; }

        public string FailReason { get; set; }

        public double ParkingTotalFee { get; set; }

        public double ParkingTotalFeeOrigin { get; set; }

        public double ParkingFee { get; set; }

        public double OrderPrice { get; set; }

        public double ChargeAmount { get; set; }

        public string PayOrderID { get; set; }

        public string ExitTime { get; set; }

        public string CreateTime { get; set; }

        public string PayType { get; set; }

        public string PayChannel { get; set; }

        public double MemberRightTimeOffset { get; set; }

        public double MemberRightAmountOffset { get; set; }

        public double ThirdPrivilegeTimeOffset { get; set; }

        public double ThirdPrivilegeAmountOffset { get; set; }

        public double BonusTimeOffset { get; set; }

        public double BonusAmountOffset { get; set; }

        public double CouponTimeOffset { get; set; }

        public double MallTimeOffset { get; set; }

        public double PaidAmount { get; set; }

        public string MallName { get; set; }

        public int ParkOrderStatus { get; set; }
        
        public int ParkRefundStatus { get; set; }
        public List<RightsModel> RightsModelList { get; set; }

        public string OrderTradeNo { get; set; } 

        public string OrderNo { get; set; }

        public int ExternCallStatus { get; set; }

        public string FeeID { get; set; }
        public string FeeAttachID { get; set; }
        public string ThirdParkCode { get; set; }
        public int CarInputType { get; set; }
    }
    public class GetParkOrderDetailRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long OrderID { get; set; }

        //add by wulefu 2018-02-06
        public long UID { get; set; }

        public string OrderTradeNo { get; set; }

        public string UUID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{OrderTradeNo}";
        }
    }

    public class GetParkOrderDetailResponse : ResponseModel<ParkOrderDetailModel>
    {

    }
}
