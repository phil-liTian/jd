
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.API.Privilege
{
    /// <summary>
    /// 付费会员修改状态 入参DTO
    /// </summary>
    public class PrivilegeChangeStatusRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 权益修改排序值 入参DTO
    /// </summary>
    public class PrivilegeChangeRankRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public int Rank { get; set; }
    }
}
