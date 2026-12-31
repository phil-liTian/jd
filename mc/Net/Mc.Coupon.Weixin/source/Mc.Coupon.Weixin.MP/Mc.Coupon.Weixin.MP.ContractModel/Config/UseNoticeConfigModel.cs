using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.MP.ContractModel.Config
{
    /// <summary>
    /// 核销通知配置信息Model
    /// </summary>
    public class UseNoticeConfigModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 通知类别
        /// </summary>
        public int NoticeType { get; set; }

        /// <summary>
        /// 券模板信息集合
        /// </summary>
        public List<RuleInfo> RuleInfos { get; set; }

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

    public class RuleInfo
    {
        public long ID { get; set; }

        public string RuleName { get; set; }

        public string RuleNo { get; set; }
    }
}
