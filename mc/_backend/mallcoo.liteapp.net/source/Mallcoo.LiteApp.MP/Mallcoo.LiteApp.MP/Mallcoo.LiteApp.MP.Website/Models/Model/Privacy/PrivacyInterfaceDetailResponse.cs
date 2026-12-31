using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class PrivacyInterfaceDetailResponse
    {
        /// <summary>
        /// 隐私接口申请
        /// </summary>
        public List<PrivacyInterfaceApplyEntity> PrivacyInterfaceApply { get; set; }
    }

    /// <summary>
    /// 隐私协议申请
    /// </summary>
    public class PrivacyInterfaceApplyEntity
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        public string ApiName { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// api描述
        /// </summary>
        public string ApiDesc { get; set; }
        /// <summary>
        /// 接口状态，该字段发起申请后才会有
        /// 状态码	说明
        /// 1:待申请开通
        /// 2:无权限
        /// 3:申请中
        /// 4:申请失败
        /// 5:已开通
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 申请单号，该字段发起申请后才会有
        /// </summary>
        public string AuditId { get; set; }
        /// <summary>
        /// 申请被驳回原因或者无权限，该字段申请驳回时才会有
        /// </summary>
        public string FailReason { get; set; }
    }
}