using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class MemberCardConfigInitRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberCardConfigInitResponse : ResponseModel
    {

    }
    #region Get


    #endregion

    /// <summary>
    /// 
    /// </summary>
    public class MemberCardConfigModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 第三方卡关联代码
        /// </summary>
        public string Code { get; set; }
        /// 会员卡图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool IsDefault { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberCardConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberCardConfigResponse : ResponseModel<List<MemberCardConfigModel>>
    {

    }

    public class MemberCardConfigNotifyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡样模本ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 动作：1，新增；2修改
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 支付宝配置类型：0 卡样通知（默认），1 开卡表单，2 项目卡模板
        /// </summary>
        public int AliPayConfigType { get; set; }
        /// <summary>
        /// 类型2的待保存卡详情参数，商场ID必须与外层一致
        /// </summary>
        public SaveAliPayProjectTemplateRequest AliPayProjectTemplate { get; set; }
    }
    public class MallCardNotifyRequest : RequestModel, ISearchKey
    {
        public long MallCardSNSID { get; set; }
        public DateTime? AliPayDeleteTaskCreateTime { get; set; }
        public string AliPayTargetTemplateID { get; set; }
        public long AliPayMigrationTaskID { get; set; }
        public string AliPayH5OpenID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 动作：1，新增；2修改;3 删除
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 第三方平台AppID
        /// </summary>
        public string AppID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class OpenCardInNotifyRequest : RequestModel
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
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }

    }

    public class GetUserCardRequest : RequestModel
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
    public class DeleteUserCardRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// AliCardID
        /// </summary>
        public string AliCardID { get; set; }
        /// <summary>
        ///AlipayUID(OpenID)
        /// </summary>
        public string AlipayUID { get; set; }

        /// <summary>
        /// 用户统一标识（暂微信会员卡使用）
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 会员卡模板ID（暂微信会员卡使用）
        /// </summary>
        public string CardID { get; set; }
    }

    public class ApliUserCardNotifyRequest : RequestModel
    {
        public long MallID { get; set; }
        public string AuthAppID { get; set; }
        public string ISVAppID { get; set; }
        public string Event_Code { get; set; }
        public string Card_Status { get; set; }
        public DateTime Process_Time { get; set; }
        public string AlipyUID { get; set; }
        public string CardType { get; set; }
        public string TemplateID { get; set; }
        public string Biz_Card_No { get; set; }
        public string External_Card_No { get; set; }
        public bool SignatureVerified { get; set; }
    }

    #region MemberCardConfigSNSModel
    /// <summary>
    /// 卡样模板与第三方平台关联表Model
    /// </summary>
    public class MemberCardConfigSNSCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡样ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool IsDefault { get; set; }
    }

    public class GetMemberCardConfigSNSRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡样ID
        /// </summary>
        public long? MemberCardConfigID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    public class GetMemberCardConfigSNSResponse : ResponseModel<List<MemberCardConfigSNSCModel>>
    {

    }

    #endregion

    public class YunshanfuUserCardNotifyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 云闪付会员卡号
        /// </summary>
        public string CardNo { get; set; }
    }

}
