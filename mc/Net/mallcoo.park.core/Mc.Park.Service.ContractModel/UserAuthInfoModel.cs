using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class UserAuthInfoModel
    {
        /// <summary>
        /// 允许使用的抵扣类型（适用于线下环境）
        /// </summary>
        public List<DeductionType> AllowDeductionTypes { get; set; }
        /// <summary>
        /// 允许使用的抵扣类型（适用于线下环境）
        /// </summary>
        public List<string> AllowOrderRecord { get; set; }
    }

    public class GetUserAuthInfoRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }

    public class GetUserAuthInfoResponse : ResponseModel<UserAuthInfoModel>
    {

    }

    public class BindUserAuthInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户允许使用的权益
        /// </summary>
        public string AllowDeductionTypes { get; set; }
    }

    public class BindUserAuthInfoResponse : ResponseModel
    {

    }
}
