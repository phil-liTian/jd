using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.GHHL
{
    public class MemberTypeUpRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        public long UID { get; set; }
        public GHHL.MemberTypeUpStatus? status { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    public class MemberTypeUpCreateRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string CardNO { get; set; }
        public string[] photos { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    public class MemberTypeUpApprovedRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// 未通过审核原因
        /// </summary>
        public string UnApprovedReason { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public MemberTypeUpStatus Status { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    public class MemberTypeUpListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public MemberTypeUpStatus Status { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }
}
