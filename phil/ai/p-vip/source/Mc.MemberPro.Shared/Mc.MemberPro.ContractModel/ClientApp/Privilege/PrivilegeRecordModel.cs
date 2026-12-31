using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MemberPro.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp
{
    /// <summary>
    /// 权益发放记录
    /// </summary>
    public class PrivilegeRecordModel
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string PrivilegeName { get; set; }
        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType Type { get; set; }
        /// <summary>
        /// 权益发放详情内容
        /// </summary>
        public string GrantContent { get; set; }
        /// <summary>
        /// 权益发放详情内容 扩展内容
        /// </summary>
        public string GrantContentExt { get; set; }
        /// <summary>
        /// 权益价值
        /// </summary>
        public double Cost { get; set; }
        /// <summary>
        /// 发放的营销资源内容
        /// </summary>
        public List<ResourceContent> ResourceContentList { get; set; }
        /// <summary>
        /// 发放/触发时间
        /// </summary>
        public DateTime GrandTime { get; set; }
    }
    public class PrivilegeRecordRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 页大小
        /// </summary>
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }
    public class PrivilegeRecordResponse : ResponseModel<List<PrivilegeRecordModel>> { }
}
