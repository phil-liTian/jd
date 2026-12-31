using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetCrmUserRequest : BaseRequest
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
    }
    public class GetCrmUserDto
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public long? id { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// 名单类型 0：未设置，1：黑名单，2：白名单
        /// </summary>
        public int? blackWhite { get; set; }

        /// <summary>
        /// 会员id
        /// </summary>
        public long? memberId { get; set; }

        /// <summary>
        /// 集团id
        /// </summary>
        public long? groupId { get; set; }

        /// <summary>
        /// 项目id
        /// </summary>
        public long? projectId { get; set; }
    }

}
