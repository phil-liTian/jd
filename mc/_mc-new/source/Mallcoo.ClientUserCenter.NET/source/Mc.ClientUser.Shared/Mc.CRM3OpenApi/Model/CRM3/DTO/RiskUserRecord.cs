using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 
    /// </summary>
    public class RiskUserRecordRequest : BaseRequest
    {
        /// <summary>
        /// 项目id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// userRefId
        /// </summary>
        public string userRefId { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        
        /// <summary>
        /// 操作类型，1：移入黑名单，2：移入白名单
        /// </summary>
        public int operateType { get; set; }
        
        /// <summary>
        /// 操作备注
        /// </summary>
        public string remark { get; set; }
        
        /// <summary>
        /// 操作人id
        /// </summary>
        public long operatorId { get; set; }
        
        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string operatorName { get; set; }

        public RiskUserRecordRequest()
        {
            operatorId = 0;
            operatorName = "IMS系统判定";
        }
    }
}
