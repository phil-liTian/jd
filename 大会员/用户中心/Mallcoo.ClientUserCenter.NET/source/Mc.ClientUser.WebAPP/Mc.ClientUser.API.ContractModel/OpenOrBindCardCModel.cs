using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class OpenOrBindCardCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }
    }

    #region Post
    public class OpenOrBindPostRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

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
        /// mcSetting
        /// </summary>
        public string mcSetting { get; set; }

        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }

        #region 微信开卡（完善用户信息）必填字段
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OauthID { get; set; }
        #endregion

        #region 选卡必填字段
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        #endregion


    }
    public class OpenOrBindPostResponse : ResponseModel<OpenOrBindCardCModel>
    {

    }
    #endregion
}
