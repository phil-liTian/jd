using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_Sub_MemberCardConfig
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 卡类别代码 （有的商场只返回代码，不返回名称，第三方CRM卡等级关联使用）
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 会员卡图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool IsDefault { get; set; }
    }
}
