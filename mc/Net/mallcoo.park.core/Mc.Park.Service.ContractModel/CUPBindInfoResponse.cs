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
    public class CUPBindInfoModel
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


    public class CUPBindInfoResponse : ResponseModel<CUPBindInfoModel>
    {
    }
    
    public class CUPBindInfoRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }

    public class PostCUPBindRequest: RequestModel, ISearchKey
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
}
