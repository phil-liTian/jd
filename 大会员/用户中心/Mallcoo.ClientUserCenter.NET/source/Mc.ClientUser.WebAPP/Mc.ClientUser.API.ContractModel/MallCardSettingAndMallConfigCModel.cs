using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 开卡配置字段 和 商场配置字段
    /// </summary>
    public class MallCardSettingAndMallConfigCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// App注册时是否需要手机验证码
        /// </summary>
        public bool IsNeedCheckMobile { get; set; }

        /// <summary>
        /// 是否支持换绑会员卡
        /// </summary>
        public bool IsChangeMallCard { get; set; }

        #region 配置
        /// <summary>
        /// 会员卡是否有密码
        /// </summary>
        public int? HavePassword { get; set; }

        /// <summary>
        /// 会员卡支付是否需要密码
        /// </summary>
        public bool CardPayHavePassword { get; set; }

        /// <summary>
        /// 是否有猫酷登录密码
        /// </summary>
        public bool HaveAppPassword { get; set; }
        
        /// <summary>
        /// 登录方式
        /// </summary>
        public List<int> LoginType { get; set; }

        /// <summary>
        /// 绑卡方式 true|是否是选卡绑定，false|填
        /// </summary>
        public int? IsSelCardToBind { get; set; }
        /// <summary>
        /// 是否支持会员卡解除绑定
        /// </summary>
        public bool IsUnbindMallCard { get; set; }

        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterOpenCard { get; set; }

        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }

        /// <summary>
        /// 是否支持会员卡开卡
        /// </summary>
        public bool IsOpenCard { get; set; }

        /// <summary>
        /// 是否支持会员卡绑卡功能
        /// </summary>
        public bool IsBindCard { get; set; }
        public bool IsBingCard { get; set; }

        /// <summary>
        /// 是否默认开卡（目前应用场景微信中）
        /// </summary>
        public bool IsAutoOpenCard { get; set; }

        /// <summary>
        /// 二维码及条形码的展示方式（1、当前形势；2、重新调用接口生成二维码）
        /// </summary>
        public bool IsCodeCustom { get; set; }

        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }

        /// <summary>
        /// 是否显示图形验证码
        /// </summary>
        public bool IsRegVerifiCode{get;set;}
        /// <summary>
        /// 是否支持用户注销账号
        /// </summary>
        public bool IsUserAccountLogout { get; set; }
        #endregion

        /// <summary>
        /// 是否使用默认模板内容
        /// </summary>
        public bool IsDefaultUserAgreementContent { get; set; }

        /// <summary>
        /// 是否允许更换手机号
        /// </summary>
        public bool IsAllowChangeMobile { get; set; }

        /// <summary>
        /// 是否允许更换账号
        /// </summary>
        public bool IsChangeAccount { get; set; }
    }


    public class MallCardSettingAndMallConfigResponse : ResponseModel<MallCardSettingAndMallConfigCModel>
    {

    }
}
