using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class CouponUseInfoModel
    {
        /// <summary>
        /// 车场配置每日用券张数
        /// </summary>
        public int CouponNumber { get; set; }

        /// <summary>
        /// 使用停车券张数
        /// </summary>
        public int UseCouponNumber { get; set; }

        /// <summary>
        /// 使用券总金额
        /// </summary>
        public double UseCouponAmountOffset { get; set; }

        /// <summary>
        /// 使用券总时长
        /// </summary>
        public double UseCouponTimeOffset { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|0:不限
        /// </summary>
        public int CouponLimitType { get; set; }
    }

    public class GetCouponUseInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{ParkID}";
        }
    }

    public class GetCouponUseInfoResponse : ResponseModel<CouponUseInfoModel>
    {

    }
}
