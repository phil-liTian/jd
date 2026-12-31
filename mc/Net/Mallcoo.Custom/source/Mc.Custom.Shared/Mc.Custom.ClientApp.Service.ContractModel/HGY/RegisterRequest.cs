using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{
    public class RegisterRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 是否需要密码
        /// </summary>
        public bool IsHavePwd { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 手机账号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// mcSetting
        /// </summary>
        public string mcSetting { get; set; }

        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }

        #region 微信/支付宝开卡（完善用户信息）必填字段
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OauthID { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 开卡用户授权token
        /// </summary>
        public string Access_Token { get; set; }
        #endregion

        #region 选卡必填字段
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否换卡
        /// </summary>
        public bool IsChangeCard { get; set; }
        #endregion

        //#region 业务来源
        ///// <summary>
        ///// 业务来源ID{开放平台：1}
        ///// </summary>
        //public int BusinessSourceID { get; set; }
        ///// <summary>
        ///// 业务来源自定义数据
        ///// </summary>
        //public string BusinessSourceData { get; set; }
        //#endregion

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public MobileType Scene { get; set; }

        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int GraphicType { get; set; }

        /// <summary>
        /// 图形验证码
        /// </summary>
        public string GraphicVCode { get; set; }
        #endregion

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// UnionID
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 是否有绑卡字段
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }
        /// <summary>
        /// 渠道ID
        /// </summary>
        public long LID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}-{Mobile}";
        }
    }
}
