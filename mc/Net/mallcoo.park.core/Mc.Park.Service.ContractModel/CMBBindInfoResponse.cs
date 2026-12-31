using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class CMBBindInfoResponse : ResponseModel<CUPBindInfoModel>
    {
    }

    /// <summary>
    /// 获取银联车主平台绑定信息
    /// </summary>
    public class CMBBindInfoModel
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
        public Enum.CUPBindStatus Status { get; set; }
        
    }

    public class CMBBindInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{PlateNo}";
        }
    }

    public class PostCMBBindRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string PlateNo { get; set; }
        public string Mobile { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{PlateNo}";
        }
    }



    public class GetCMBNetPaymentRequest : RequestModel, ISearchKey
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

    public class GetCMBNetPaymentResponse : ResponseModel<GetCMBNetPaymentModel>
    {

    }

    public class GetCMBNetPaymentModel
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

    public class GetCMBNetPaymentCallBackRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public string PlateNo { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetCMBCancelPaymentResponse : ResponseModel<GetCMBCancelPaymentModel>
    {

    }

    public class GetCMBCancelPaymentModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }
    }

    public class GetCMBCancelPaymentRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }
}
