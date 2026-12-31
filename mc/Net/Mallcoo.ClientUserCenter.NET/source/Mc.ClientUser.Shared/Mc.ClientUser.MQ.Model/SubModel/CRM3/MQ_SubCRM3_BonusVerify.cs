using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_SubCRM3_BonusVerify
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string refId { get; set; }
        /// <summary>
        /// 获得积分值
        /// </summary>
        public double bonus { get; set; }
        /// <summary>
        /// 会员当前可用积分
        /// </summary>
        public double currentBonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus auditStatus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction bonusAction { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime auditTime { get; set; }
        /// <summary>
        /// 处理备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 异步处理状态[0：未设置,1：成功,2：待处理,3：处理中,4：失败
        /// 当auditStatus=审核通过时，才会有异步积分处理状态
        /// </summary>
        public BonusAsyncStatus? asyncStatus { get; set; }
    }
}
