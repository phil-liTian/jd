using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GradeRecordCModel
    {
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 消费积分ID
        /// </summary>
        public long ConsumeBonusID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string TitleAfter { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public string TitleBefore { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID { get; set; }
        /// <summary>
        /// 是否手动调整
        /// </summary>
        public bool IsHandadjustment { get; set; }
        /// <summary>
        /// 升级后积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 升降级时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }


        /// <summary>
        /// 计算时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }

    public class GetGradeRecordRequest : RequestModel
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

    public class GetGradeRecordResponse : ResponseModel<List<GradeRecordCModel>>
    {

    }

    public class GetLastGradeRecordResponse : ResponseModel<GradeRecordCModel>
    {

    }
}
