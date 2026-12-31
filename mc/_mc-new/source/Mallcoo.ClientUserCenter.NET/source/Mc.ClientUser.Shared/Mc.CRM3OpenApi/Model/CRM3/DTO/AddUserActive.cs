using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class AddUserActive : BaseRequest
    {
        /// <summary>
        /// 激活时间
        /// </summary>
        public DateTime activeTime { get; set; }
        /// <summary>
        /// 激活项目ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
    }
}
