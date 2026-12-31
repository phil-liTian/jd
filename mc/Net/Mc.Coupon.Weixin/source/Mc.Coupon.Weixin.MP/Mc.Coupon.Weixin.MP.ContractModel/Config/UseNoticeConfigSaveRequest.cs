using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.ContractModel.Config
{
    /// <summary>
    /// 保存核销通知第三方配置信息入参DTO
    /// </summary>
    public class UseNoticeConfigSaveRequest
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 通知类别
        /// </summary>
        public int NoticeType { get; set; }

        /// <summary>
        /// 券模板ID集合
        /// </summary>
        public List<long> RuleIDs { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PubKey { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public string IdentityID { get; set; }

        /// <summary>
        /// 接口url
        /// </summary>
        public string Url { get; set; }
    }
}
