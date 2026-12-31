using Mc.Mall.Enum;
using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Mc.ClientUser.Entity.MemberServiceDesk;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Entity;
using Repository.IEntity;

namespace Mc.ClientUser.Service.ContractModel.MPAPI
{
    #region 客服台查询
    public class MemberSearchRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 参数类型 1|根据手机号查询 2|根据会员卡号查询 3| 根据用户ID查询 4|根据外部编号查询 5|根据动态会员卡号查询 
        /// 6|根据公众号openid查询 7|根据小程序openid查询 8|根据支付宝UID查询 9|根据云闪付userId查询 10|根据抖音小程序openid查询
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public string Key { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Key);
        }
    }


    public class MemberSearchResponse : ResponseModel<MemberSearchCModel>
    {

    }

    public class MemberSearchCModel
    {
        /// <summary>
        /// 用户信息
        /// </summary>
        public UserMSDModel User { get; set; }

        /// <summary>
        /// 会员卡信息
        /// </summary>
        public MallCardMSDModel MallCard { get; set; }

        /// <summary>
        /// 获取可见的用户资料
        /// </summary>
        public List<UserInfoMSDModel> MSDUserInfoViewModelList { get; set; }

        /// <summary>
        /// 查询标签
        /// </summary>
        public List<string> ViewableTagList { get; set; }

        /// <summary>
        /// 获取客服台自定义跳转业务操作
        /// </summary>
        public List<CustomJumpConfig> CustomJumpList { get; set; }

        /// <summary>
        /// 客服台可操作
        /// </summary>
        public List<MSDCanOperateAction> OperateList { get; set; }

        /// <summary>
        /// 客服台可跳转业务操作
        /// </summary>
        public List<MSDCanJumpAction> JumpList { get; set; }

        /// <summary>
        ///  客户经理名称【本次不实现】
        /// </summary>
        //public string ManagerRealName { get; set; }

    }

    /// <summary>
    /// 用户信息
    /// </summary>
    public class UserMSDModel
    {
        //
        // 摘要:
        //     自增主键
        [BsonId]
        public long ID { get; set; }

        //
        // 摘要:
        //     平台版本 1：标准版，项目版
        public int PlatForm { get; set; }

        //
        // 摘要:
        //     昵称
        public string NickName { get; set; }

        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }

        //
        // 摘要:
        //     商场id
        public long MallID { get; set; }

        //
        // 摘要:
        //     商场id, 注册来源商场
        public string MallName { get; set; }

        //
        // 摘要:
        //     项目类型
        public long ProjectType { get; set; }

        //
        // 摘要:
        //     猫酷账号
        public long MallcooNo { get; set; }

        //
        // 摘要:
        //     手机（登录账号）
        public string Mobile { get; set; }

        //
        // 摘要:
        //     最后登录的ip
        public string IP { get; set; }

        //
        // 摘要:
        //     状态
        public Status Status { get; set; }

        //
        // 摘要:
        //     更新时间
        public DateTime UpdateTime { get; set; }

        //
        // 摘要:
        //     修改人ID
        public long UpdatorID { get; set; }

        //
        // 摘要:
        //     修改人
        public string Updator { get; set; }

        //
        // 摘要:
        //     创建时间
        public DateTime CreateTime { get; set; }

        //
        // 摘要:
        //     最后登录时间
        public DateTime? LastLoginTime { get; set; }

        //
        // 摘要:
        //     手机认证状态
        public MobileVerStatus MobileVerStatus { get; set; }

        //
        // 摘要:
        //     登录次数
        public long LoginCount { get; set; }

        //
        // 摘要:
        //     项目版来源UID
        public long PPUID { get; set; }

        //
        // 摘要:
        //     邀请人UID
        public long InvitedUID { get; set; }

        //
        // 摘要:
        //     设备来源
        public DataSource? DataSource { get; set; }

        //
        // 摘要:
        //     业务来源ID{开放平台：1}
        public int BusinessSourceID { get; set; }

        //
        // 摘要:
        //     业务来源自定义数据
        public string BusinessSourceData { get; set; }

        //
        // 摘要:
        //     BI同步数据时间
        public DateTime BISyncTime { get; set; }

        //
        // 摘要:
        //     是否是用户自行注销
        public bool IsUserLoginOff { get; set; }

        //
        // 摘要:
        //     注销时间
        public DateTime LoginOffTime { get; set; }

        //
        // 摘要:
        //     是否注销(2021-11-8 与会员表统一使用)
        public bool IsLoginOff { get; set; }

        //
        // 摘要:
        //     LogicID
        public long? LogicID { get; set; }

    }

    /// <summary>
    /// 会员卡信息
    /// </summary>
    public class MallCardMSDModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        #region 会员卡基础
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 缓存积分
        /// </summary>
        public double CacheBonus { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分(累计的,该字段废弃)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否来自第三方
        /// </summary>
        public bool IsFromThird { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        public bool IsBindCard { get; set; }
        /// <summary>
        /// 手机认证状态(词字段在2.0 版本中以迁至user表中，2.0发布后该字段废弃删除)
        /// </summary>
        public AuthStatus AuthStatus { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
        /// <summary>
        /// 同步时间（第三方会员卡同步）
        /// </summary>
        public DateTime SyncTime { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// BI同步数据时间
        /// </summary>
        public DateTime BISyncTime { get; set; }
        #endregion

        #region 开卡字段
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 居住地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 星云会员卡
        /// </summary>
        public string XingYUNCardNO { get; set; }
        #endregion

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }

        #endregion

        #region 集团商场
        /// <summary>
        /// 是否集团商场激活方式开卡
        /// </summary>
        public bool IsActive { get; set; }
        #endregion
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
        /// <summary>
        /// 开卡来源商场名称
        /// </summary>
        public string SourceMallName { get; set; }
        /// <summary>
        /// 数据恢复字段
        /// </summary>
        public string ReSetDesc { get; set; }
        #region 会员注销相关
        /// <summary>
        /// 注销时间
        /// </summary>
        public DateTime LoginOffTime { get; set; }
        /// <summary>
        /// 是否注销
        /// </summary>
        public bool IsLoginOff { get; set; }
        #endregion
        /// <summary>
        /// 会员解绑时间
        /// </summary>
        public DateTime UnBindTime { get; set; }
        /// <summary>
        /// LogicID
        /// </summary>
        public long? LogicID { get; set; }
    }

    /// <summary>
    /// 获取可见的用户资料
    /// </summary>
    public class UserInfoMSDModel
    {
        /// <summary>
        /// 会员卡自增主键
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public string Value { get; set; }
    }

    public class ProvinceCityAreaViewModel
    {
        public long? ProvinceID { get; set; }

        public long? CityID { get; set; }

        public long? DistrictsID { get; set; }

        public string Province { get; set; }

        public string City { get; set; }

        public string Districts { get; set; }
    }

    /// <summary>
    /// 客服台可跳转业务操作
    /// </summary>
    public class JumpListModel
    {
        /// <summary>
        /// 客服台可跳转业务操作
        /// </summary>
        public MSDCanJumpAction mSDCanJumpAction;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url;
    }

    public class BITagViewModel
    {
        public string tag_name { get; set; }
        public string tag_group { get; set; }
        public string tag_category { get; set; }
    }
    #endregion

    #region 商场基本配置类获取

    public class MallConfigGetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


    }

    public class MallConfigGetResponse : ResponseModel<MallConfigCModel>
    {

    }

    public class MallConfigCModel
    {
        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        public bool IsInternationalMobileNumber { get; set; }

        /// <summary>
        /// 国际手机号集合（当前商场支持）
        /// </summary>
        public List<InternationalMobileCodeModel> InternationalMobileCodeList { get; set; }

    }


    public class InternationalMobileCodeModel
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }
    }

    public class BonusRemarkConfigGetResponse : ResponseModel<BonusRemarkConfig>
    {

    }

    public class MemberCardConfigMPGetResponse : ResponseModel<List<MemberCardConfig>>
    {

    }

    #endregion

    #region 二级table
    public class TableSearchRequest : RequestModel, ISearchKey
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
        /// 参数类型 
        /// 11|手机号变更记录 12|用户冻结解冻记录 13| 会员冻结解冻记录 14|平台账号绑定信息 15|用户资料修改记录 
        /// 21|升降级记录 
        /// 31|积分变更记录 32|预清零积分 33|消费积分记录
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// PageIndex
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// PageSize
        /// </summary>
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }

    public class TableSearchResponse : ResponseModel<TableSearchResponseBase>
    {
    }

    public abstract class TableSearchResponseBase
    {

    }

    public class ChangeMobileHistoryResponse : TableSearchResponseBase
    {
        public List<ChangeMobileHistory> List { get; set; }

    }
    public class ChangeUserStatusHistoryResponse : TableSearchResponseBase
    {
        public List<ChangeUserStatusHistory> List { get; set; }

    }

    public class SNSAccountResponse : TableSearchResponseBase
    {
        /// <summary>
        /// 微信公众号
        /// </summary>
        public UserSNSInfo UserSNSInfo { get; set; }

        /// <summary>
        /// 微信小程序
        /// </summary>
        public List<WXOpenidAndMimi> WXOpenidAndMimiList { get; set; }

        /// <summary>
        /// SNS用户信息(支付宝用户)
        /// </summary>
        public UserSNSInfo UserSnsInfoByAli { get; set; }

        /// <summary>
        /// SNS用户信息(抖音用户)
        /// </summary>
        public UserSNSInfo UserSnsInfoDouYin { get; set; }

    }

    public class GetUserInfoChangeHistoryMSDReponse : TableSearchResponseBase
    {
        public List<UserInfoChangeHistoryModel> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    public class GetGradeRecordMSDReponse : TableSearchResponseBase
    {
        public List<GradeRecordCModel> List { get; set; }

        public List<MemberCardConfig> MCCList { get; set; }
    }

    public class BonusHistoryMSDReponse : TableSearchResponseBase
    {
        public List<BonusHistoryMSDModel> List { get; set; }
    }

    public class BonusHistoryMSDModel
    {
        /// <summary>
        /// 积分时间
        /// </summary>
        public string BonusTime { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 变动描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 积分类型
        /// </summary>
        public string BonusType { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

    public class UserExpiredBounsMSDResponse : TableSearchResponseBase
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分到期时间（显示清零时间）
        /// </summary>
        public DateTime ClearTime { get; set; }
        /// <summary>
        /// 实际清零时间
        /// </summary>
        public DateTime RealClearTime { get; set; }
        /// <summary>
        /// 清零详情
        /// </summary>
        public List<ExpiredBounsDetail> ExpiredBounsDetails { get; set; }
    }

    public class GetConsBonusHistoryListMSDReponse : TableSearchResponseBase
    {
        public List<ConsBonusHistoryMSDModel> List { get; set; }


        public List<MemberCardConfig> MCCList { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    public class ConsBonusHistoryMSDModel : IAutoIncr<long>
    { 
        /// <summary>
        /// 编号
         /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }


        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        #region 消费积分相关
        /// <summary>
        ///业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 实际消费金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        /// 已退消费金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 已退消费积分
        /// </summary>
        public double ReturnBonus { get; set; }
        /// <summary>
        /// 退货单lock
        /// </summary>
        public bool ReturnLock { get; set; }
        /// <summary>
        /// 退单状态
        /// </summary>
        public ConsRefundType ConsRefundType { get; set; }
       
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        
        #endregion

        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
      

        #region 积分审核字段
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditorTime { get; set; }
        #endregion
        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime? InvalidTime { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string InvalidDesc { get; set; }
    }

    #endregion

    #region 升降级进度
    public class GetMallCardUpDeConditionRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }

    public class GetMallCardUpDeConditionReponse : ResponseModel<GetMallCardUpDeConditionModel>
    {
    }

    public class GetMallCardUpDeConditionModel
    {
        public string MallCardUpConditionTitle { get; set; }

        public string MallCardDeConditionTitle { get; set; }
    }

    #endregion

}
