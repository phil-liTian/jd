using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 用户注册 入参
    /// </summary>
    public class UpdateMemberCardLevelRequest : BaseRequest
    {
        /// <summary>
        /// 项目Id
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 目标卡ID
        /// </summary>
        public long positionMemberCardConfigId { get; set; }
        /// <summary>
        /// 调整方式（0:不限制；1:只升级；2:只降级；）
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// 操作人id
        /// </summary>
        public long operateId;
        /// <summary>
        /// 操作人姓名
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public string @operator { get; set; }
    }
}
