using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel.LocalCRM
{
    public class BonusVerifyMQRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 获得积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 会员当前可用积分
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus BonusVerifyStatus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime BonusVerifyTime { get; set; }
        /// <summary>
        /// 处理备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 异步处理状态[0：未设置,1：成功,2：待处理,3：处理中,4：失败
        /// 当auditStatus=审核通过时，才会有异步积分处理状态
        /// </summary>
        public BonusAsyncStatus? AsyncStatus { get; set; }
    }
}
