using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 注销接口
    /// </summary>
    public class LogOfMemberRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 0:注销,1:删除
        /// </summary>
        public int logOffType { get; set; }

        public LogOfMemberRequest()
        {
        }
    }
}
