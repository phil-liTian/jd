using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 更改手机号
    /// </summary>
    public class ChangeUserMobileRequest:BaseRequest
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 集团Id
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long modifyUserId { get; set; }

        /// <summary>
        /// 修改人姓名
        /// </summary>
        public string modifyUserName { get; set; }

        public ChangeUserMobileRequest()
        { 
        }
    }
}
