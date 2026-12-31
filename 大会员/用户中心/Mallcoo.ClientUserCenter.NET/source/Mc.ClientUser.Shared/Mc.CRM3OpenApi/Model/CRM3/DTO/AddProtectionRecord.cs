using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 添加保级记录接口
    /// </summary>
    public class AddProtectionRecordRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        public AddProtectionRecordRequest()
        {
        }
    }
}
