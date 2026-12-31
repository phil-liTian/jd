using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class AliPayVipMemberModel
    {
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>

        public double Bonus { get; set; }
        /// <summary>
        /// 淘宝昵称
        /// </summary>
        public string TaoBao_Nick { get; set; }
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>

        public long? CardTypeID { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>

        public string CardTitle { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>

        public string CardNo { get; set; }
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
    }

    /// <summary>
    /// 卡模板Request
    /// </summary>
    public class AliPayVipCardConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string TemplateID { get; set; }
        /// <summary>
        /// 卡模板名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public string CardType { get; set; }
    }

    public class AliPayVipMemberRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户签约时的pid
        /// </summary>
        public string MerchantPartnerID { get; set; }
        /// <summary>
        /// 蚂蚁统一会员ID
        /// </summary>
        public string UserID { get; set; }
        /// <summary>
        /// 个人用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public Mall.Enum.GenderType? Sex { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 商圈会员卡号
        /// </summary>
        public string BizCardNo { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string TemplateID { get; set; }
    }
    /// <summary>
    /// 天猫绑定会员
    /// </summary>
    public class BindTmallMemberRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 淘宝昵称
        /// </summary>
        public string TaoBao_Nick { get; set; }
        /// <summary>
        /// 绑定类型 1：绑定，2：解绑
        /// </summary>
        public int BindType { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户资料
        /// </summary>
        public string UserInfo { get; set; }

    }
    public class BindTmallMemberResponse : ResponseModel<AliPayVipMemberModel>
    {
        
    }
}
