using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MallCardUpDeRequest : RequestModel
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public DateTime ChangeDateTime { get; set; }
    }

    public class MallCardUpDeResponse : ResponseModel
    {

    }

    /// <summary>
    /// 用户消费And积分月度表重算Request
    /// </summary>
    public class UserCAndBMonthRecalculateRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeDateTime { get; set; }
    }

    /// <summary>
    /// 用户消费And积分月度表重算Response
    /// </summary>
    public class UserCAndBMonthRecalculateResponse : ResponseModel
    {

    }

    /// <summary>
    /// 添加保级记录Request
    /// </summary>
    public class AddProtectionRecordRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    /// <summary>
    /// 只升级会员等级并写入降级白名单
    /// </summary>
    public class UpgradeMemberLevelWithWhiteRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方CRM关联ID【RefID_get、Mobile、CardNo 三个最少选一个填写】
        /// </summary>
        public string RefID_get { get; set; }
        /// <summary>
        /// 手机号码【RefID_get、Mobile、CardNo 三个最少选一个填写】
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号【RefID_get、Mobile、CardNo 三个最少选一个填写】
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户中心卡ID
        /// </summary>
        public long PositionMemberCardConfigId { get; set; }
        /// <summary>
        /// 白名单有效期开始，空且结束空=永久
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 白名单有效期结束，空且开始空=永久
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateId { get; set; }
        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 等级调整备注
        /// </summary>
        public string Remark { get; set; }
    }
}
