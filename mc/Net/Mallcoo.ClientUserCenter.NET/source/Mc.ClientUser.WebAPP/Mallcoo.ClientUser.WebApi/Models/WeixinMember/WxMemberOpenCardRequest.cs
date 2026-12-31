using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public sealed class WxMemberOpenCardRequest : RequestModel
    {
        /// <summary>
        /// 验证通过
        /// </summary>
        /// <returns></returns>
        private bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(OpenID)
                   && !string.IsNullOrWhiteSpace(MiniOpenID)
                   && MallID > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public WxMemberOpenCardRequest WithMiniAppID(string miniAppId)
        {
            if (this != null)
            {
                MiniAppID = miniAppId;
            }
            return this;
        }

        /// <summary>
        /// 参数验证失败
        /// </summary>
        /// <returns></returns>
        public bool IsInvalid() => !IsValid();
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 公众号OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniAppID { get; set; }
        /// <summary>
        /// 用户信息
        /// </summary>
        public string userInfo { get; set; }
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
        /// <summary>
        /// AccessToken
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// UnionID
        /// </summary>
        public string UnionID { get; set; }
        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InvitedUID { get; set; }

        #region 风控中心参数

        /// <summary>
        /// 是否启用风控检查（Controller 层设置）
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 风控核验相关参数（当风控处置为需要核验时，需要传入）
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }

        /// <summary>
        /// 用户IP
        /// </summary>
        public string IP { get; set; }

        #endregion
    }
}