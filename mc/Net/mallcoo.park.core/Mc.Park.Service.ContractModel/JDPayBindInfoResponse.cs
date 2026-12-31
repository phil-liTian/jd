using System;
using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 获取银联车主平台绑定信息
    /// </summary>
    public class JDPayBindInfoModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 授权状态
        /// </summary>
        public CUPBindStatus Status { get; set; }

        /// <summary>
        /// 银联返回的订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 银联返回的签约号
        /// </summary>
        public string SignId { get; set; }
    }


    public class JDPayBindInfoResponse : ResponseModel<JDPayBindInfoModel>
    {
    }

    public class JDPayBindInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string PlateNo { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }

    public class PostJDPayBindRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string OrderId { get; set; }
        public string SignId { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }


    public class GetJDPayNetPaymentRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public string ReturnUrl { get; set; }
        public string NoticeUrl { get; set; }
        public string NoticePara { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetJDPayNetPaymentResponse : ResponseModel<GetJDPayNetPaymentModel>
    {

    }

    public class GetJDPayNetPaymentModel
    {

        /// <summary>
        /// 
        /// </summary>
        public string url { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string jsondata { get; set; }
    }

    public class JDNetPaymentCallBackRequest : RequestModel, ISearchKey
    {
        public string merId { get; set; }
        public string merType { get; set; }

        public string charset { get; set; }

        public string formatType { get; set; }
        public string sign { get; set; }

        public string encType { get; set; }

        public string data { get; set; }

        public string GetSearchKey()
        {
            return $"{merId}";
        }
    }

    public class GetJDPayNetPaymentCallBackRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public string PlateNo { get; set; }

        public string OrderId { get; set; }
        public string SignId { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetJDPayCancelPaymentResponse : ResponseModel<GetJDPayCancelPaymentModel>
    {

    }

    public class GetJDPayCancelPaymentModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }
    }

    public class GetJDPayCancelPaymentRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public string outTradeNo { get; set; } = "";

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{outTradeNo}";
        }
    }
}
