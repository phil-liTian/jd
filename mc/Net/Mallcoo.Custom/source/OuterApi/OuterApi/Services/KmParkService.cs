using OuterApi.Models;
using System;

namespace OuterApi.Services
{
    public partial class KmParkService
    {
        private static string ParkUrl = "https://m.mallcoo.cn/a/parking/11206/ParkFee/FeeDetails?pid=634&plate={0}";
        public static ParkResultData httpInvoke(ParkReqData parkReq)
        {
            ParkResultData parkResult = new ParkResultData()
            {
                status = "success",
                datas = new ParkResult()
                {
                    qrCode = string.Format(ParkUrl, parkReq.plate),
                    timeStamp = ((DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000).ToString()
                }
            };
            return parkResult;
        }
    }

    public class ParkReqData : RequestModel, Raven.Rpc.IContractModel.ISearchKey
    {
        /// <summary>
        /// 场库编号
        /// </summary>
        public string parkNumber { get; set; }
        /// <summary>
        /// 支付订单号
        /// </summary>
        public string plate { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public string outTradeNo { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string payCharge { get; set; }

        public string GetSearchKey()
        {
            return "parkNumber:" + parkNumber;
        }
    }

    public class ParkResultData : ResponseModel
    {
        public string status { get; set; }
        public ParkResult datas { get; set; }
        public override string GetCode()
        {
            if (status == "success")
            {
                Code = 1;
            }
            return base.GetCode();
        }
    }
    public class ParkResult
    {
        public string qrCode { get; set; }
        public string timeStamp { get; set; }
    }
}