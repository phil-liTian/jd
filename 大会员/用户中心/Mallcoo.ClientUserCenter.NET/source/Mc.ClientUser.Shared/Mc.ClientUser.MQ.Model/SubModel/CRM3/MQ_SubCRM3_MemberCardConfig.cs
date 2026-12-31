using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_SubCRM3_MemberCardConfig
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        ///项目ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 卡样ID
        /// </summary>
        public long memberCardConfigId { get; set; }
        /// <summary>
        /// 会员池ID
        /// </summary>
        public long memberPoolId { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 卡类别代码 （有的商场只返回代码，不返回名称，第三方CRM卡等级关联使用）
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel cardLevel { get; set; }

        /// <summary>
        /// 会员卡图片
        /// </summary>
        public string photo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int bizStatus { get; set; }
        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool isDefault { get; set; }
    }
}
