using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.Member
{
    public class MemberDetailModel
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 返回错误信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
      /// <summary>
      /// 生日
      /// </summary>
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 邮箱  
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 该商场的卡等级
        /// </summary>
        public List<MemberCardConfigModel> CardConfigs { get; set; }
        /// <summary>
        /// 获取会员卡升级相差条件
        /// </summary>
        public List<double> GradeConditionDeg { get; set; }
        /// <summary>
        ///  目标会员卡名称
        /// </summary>
        public string MemberCardName { get; set; }
        /// <summary>
        ///  目标会员卡ID
        /// </summary>
        public long MemberCardID { get; set; }
        /// <summary>
        /// 当前会员卡ID
        /// </summary>
        public long CurrentMemberCardID { get; set; }
        /// <summary>
        /// 当前会员卡名称
        /// </summary>
        public string CurrentMemberCardName { get; set; }
        /// <summary>
        ///  / 升级会员卡条件
        /// </summary>
        public List<GradeConditionModelItem> GradeConditionList { get; set; }
        //
        // 摘要:
        //     会员积分（第三那方CRM非实时）
        public double Bonus { get; set; }
        //
        // 摘要:
        //     会员卡开卡时间
        public DateTime? MallCardApplyTime { get; set; }
        //
        // 摘要:
        //     证件号
        public string Credentials { get; set; }
        //
        // 摘要:
        //     证件类型
        public CredentialsType CredentialsType { get; set; }
        /// <summary>
        /// 英文名
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 住址
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        ///消费总额
        /// </summary>
        public string PaymentAmountSum{ get; set; }
    }
    /// <summary>
    /// 升级会员卡条件
    /// </summary>
    public class GradeConditionModelItem
    {
        /// <summary>
        /// 升级条件值
        /// </summary>
        public string ConditionValue { get; set; }

        /// <summary>
        /// 进度值（360）
        /// </summary>
        public double ProgressRate { get; set; }

        public string ConditionTitle { get; set; }
    }


    public class BIMemberConsumeTotal {
        public decimal payment_amount_sum_25001 { get; set; }

        public string membercard_no_dim { get; set; }

       public string _mobile_dim { get; set; }

    }
}