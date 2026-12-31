using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetMemberPoolConfig
    {
    }

    public class GetMemberPoolConfigRequest : BaseRequest
    {
        public long projectId { get; set; }

        public GetMemberPoolConfigRequest()
        {

        }
    }

    public class MemberPoolConfigDTO
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 会员池ID
        /// </summary>
        public long memberPoolId { get; set; }

        /// <summary>
        /// 是否默认卡号规则 0:否|1:是
        /// </summary>
        public int isCardnoDefault { get; set; }

        /// <summary>
        /// 自定义卡号前缀
        /// </summary>
        public string cardnoPre { get; set; }

        /// <summary>
        /// 卡号长度
        /// </summary>
        public int cardnoLength { get; set; }

        /// <summary>
        /// 财年月份
        /// </summary>
        public int fiscalStartMonth { get; set; }

        /// <summary>
        /// 是否开启自动升级 0:否|1:是
        /// </summary>
        public int isAutoUpgrade { get; set; }

        /// <summary>
        /// 是否开启自动降级 0:否|1:是
        /// </summary>
        public int isAutoDegrade { get; set; }

        /// <summary>
        /// 是否开启降级计算 0:否|1:是
        /// </summary>
        public int isDegradeCalculate { get; set; }
    }
}
