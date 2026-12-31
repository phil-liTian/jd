
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车场
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Park : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场地址
        /// </summary>
        public string MallAddress { get; set; }

        #region 车场基础信息
        /// <summary>
        /// 停车场ID
        /// </summary>
        [Obsolete]
        public int ParkID { get; set; }

        /// <summary>
        /// 停车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 第三方支付的车场ID
        /// </summary>
        public string ThirdPayParkID { get; set; }

        /// <summary>
        /// 微信无感支付-公众号ID add by wulefu 2018-03-22
        /// </summary>
        public string OfficialAccountsID { get; set; }

        /// <summary>
        /// 微信无感支付-商户号 add by wulefu 2018-03-22
        /// </summary>
        public string ShopAccountsID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 收费提示
        /// </summary>
        [Obsolete]
        public string FeeTips { get; set; }

        /// <summary>
        /// 车场地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string Tel { get; set; }
        #endregion

        #region 车场楼层与CMS楼层对应关系
        /// <summary>
        /// 楼层名称（多个逗号分隔）
        /// </summary>
        public string FloorNames { get; set; }

        /// <summary>
        /// cms后台楼层名称（多个逗号分隔）
        /// </summary>
        public string CMSFloorNames { get; set; }

        /// <summary>
        /// cms楼层和第三方停车场楼层对应配置
        /// </summary>
        public List<Mc.Park.Entity.ParkFloorConfig> FloorConfigList { get; set; }
        #endregion

        #region 前端配置
        /// <summary>
        /// Logo
        /// </summary>
        public string ParkIndexLogo { get; set; }

        /// <summary>
        /// Logo跳转地址
        /// </summary>
        public string ParkIndexLogoHref { get; set; }

        /// <summary>
        /// C端权益配置说明
        /// </summary>
        public string DeduContent { get; set; }

        /// <summary>
        /// 是否隐藏剩余车位数，默认为否
        /// </summary>
        public bool IsHideVacancy { get; set; }

        /// <summary>
        /// 缴费查询方式 (0:输入车牌号，1:磁卡，2:二维码小票，3:条形码小票)
        /// </summary>
        public int PaymentSearchType { get; set; }

        /// <summary>
        /// 缴费样式(0:使用旧版 1:使用新版)
        /// </summary>
        public int PaymentStyle { get; set; }

        /// <summary>
        /// 记车位方式 （0:蓝牙，1:视频, 2:车位号, 3:视频无地图）
        /// </summary>
        public int RemeberSpaceType { get; set; }

        /// <summary>
        /// 二维码、一维码页面模板
        /// </summary>
        public List<ParkPageTemplate> Templates { get; set; }

        /// <summary>
        /// 是否支持车辆快照
        /// </summary>
        public bool IsSupportCarSnapshot { get; set; }

        /// <summary>
        /// 是否支持新版扫码配置模板--条形码
        /// </summary>
        public bool IsSupportNewTemplateToBarCode { get; set; }

        /// <summary>
        /// 是否支持新版扫码配置模板--二维码
        /// </summary>
        public bool IsSupportNewTemplateToQrCode { get; set; }

        /// <summary>
        /// 停车功能按钮集合
        /// </summary>
        public List<ParkingButton> ParkingButtonList { get; set; }

        /// <summary>
        /// 默认省市区
        /// </summary>
        public string DefaultProvince { get; set; }

        /// <summary>
        /// 缴费说明
        /// </summary>
        public string PayDesc { get; set; }

        /// <summary>
        /// 是否显示车位信息
        /// </summary>
        public bool? IsShowParkLocation { get; set; }

        /// <summary>
        /// 预约说明
        /// </summary>
        [Obsolete]
        public string ReserveDesc { get; set; }

        /// <summary>
        /// 寻车跳转地址
        /// </summary>
        public string CarLocationUrl { get; set; }

        /// <summary>
        /// 是否显示引导绑车弹窗
        /// </summary>
        public bool? IsShowCarBindGuide { get; set; }

        /// <summary>
        /// 是否支持港澳台
        /// </summary>
        public bool IsSupportSpecailRegion { get; set; }

        #endregion

        #region 停车费支付 
        /// <summary>
        /// 线下支持的抵扣类型
        /// </summary>
        public List<DeductionType> OfflineDeductionTypes { get; set; }

        /// <summary>
        /// 缴费支持的支付方式
        /// </summary>
        public List<PaymentSupporType> PaymentSupportTypes { get; set; }

        /// <summary>
        /// 券使用限制  1:每天x张|0:不限|2:每次使用
        /// </summary>
        public int CouponLimitType { get; set; }

        /// <summary>
        /// 券使用限制 设定每天使用张数
        /// </summary>
        public int CouponUseNumber { get; set; }

        /// <summary>
        /// 券使用限制 设定每次使用张数
        /// </summary>
        public int CouponUseNumberEveryTime { get; set; }

        /// <summary>
        /// 是否接入支付中心
        /// </summary>
        public bool IsAccessPC { get; set; }


        /// <summary>
        /// 积分换算规则 多少积分换算X元
        /// </summary>
        public double BonusConvertRules { get; set; }

        /// <summary>
        /// 积分兑换基本单位（元）
        /// </summary>
        public double BaseBonusConvertUnit { get; set; }

        /// <summary>
        /// 是否开启积分单位
        /// </summary>
        public bool IsOpenBonusUnit { get; set; }

        /// <summary>
        /// 积分兑换单位
        /// </summary>
        public double BonusConvertUnit { get; set; }

        /// <summary>
        /// 是否含有商场补贴
        /// </summary>
        public bool IsHaveMallAllowance { get; set; }

        /// <summary>
        /// 是否含有第三方优惠
        /// </summary>
        public bool IsHaveThirdPrivilege { get; set; }

        /// <summary>
        /// 用户端描述文字
        /// </summary>
        public string ThirdPrivilegeDescribe { get; set; }

        /// <summary>
        /// 商场补贴
        /// </summary>
        public List<MallAllowance> MallAllowances { get; set; }

        /// <summary>
        /// 商场补贴频次（0|首单免，1|每天一次）
        /// </summary>
        public int MallAllowanceFrequency { get; set; }

        /// <summary>
        /// 补贴开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? MallAllowanceStart { get; set; }

        /// <summary>
        /// 补贴结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? MallAllowanceEnd { get; set; }

        /// <summary>
        /// 注册引导
        /// </summary>
        public string RegisterGuide { get; set; }

        /// <summary>
        /// 会员权益
        /// </summary>
        public List<MemberRight> MemberRights { get; set; }

        /// <summary>
        /// 会员权益绑定按钮
        /// </summary>
        public bool IsMemberRightsBindNeed { get; set; }

        /// <summary>
        /// 会员权益 未绑定描述
        /// </summary>
        public string MemberRightsBindNeedDesc { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟）
        /// </summary>
        public double DelayTime { get; set; }

        /// <summary>
        /// 是否支持申请发票
        /// </summary>
        public bool IsForInvoice { get; set; }

        /// <summary>
        ///  取发票说明
        /// </summary>
        public string ForInvoiceDesc { get; set; }

        /// <summary>
        /// 是否支持0元支付
        /// </summary>
        public bool IsShowParkZeroPay { get; set; }

        /// <summary>
        /// 付费会员C端显示字段
        /// </summary>
        public string PaidMemberTitle { get; set; }

        /// <summary>
        /// 付费会员权益
        /// </summary>
        public MemberRight PaidMemberRight { get; set; }


        /// <summary>
        /// 付费会员使用限制  1:每天x张|0:不限
        /// </summary>
        public int PaidMemberLimitType { get; set; }

        /// <summary>
        /// 付费会员使用限制 设定每天使用张数
        /// </summary>
        public int PaidMemberNumber { get; set; }

        /// <summary>
        /// 商场补贴 是否智选
        /// </summary>
        public bool MallAllowanceIsIntellegent { get; set; }

        /// <summary>
        /// 付费会员 是否智选
        /// </summary>
        public bool PaidMemberIsIntellegent { get; set; }

        /// <summary>
        /// 会员权益 是否智选
        /// </summary>
        public bool MemberRightsIsIntellegent { get; set; }

        /// <summary>
        /// 积分 是否智选
        /// </summary>
        public bool BonusIsIntellegent { get; set; }

        /// <summary>
        /// 积分 是否0元限制
        /// </summary>
        public bool BonusZeroLimit { get; set; }

        /// <summary>
        /// 停车券 是否智选
        /// </summary>
        public bool CouponIsIntellegent { get; set; }

        /// <summary>
        /// 停车券 是否允许超过实付
        /// </summary>
        public bool CouponCanExceed { get; set; }

        /// <summary>
        /// 停车券 绑定按钮
        /// </summary>
        public bool IsCouponBindNeed { get; set; }
        /// <summary>
        /// 停车券 未绑定描述
        /// </summary>
        public string CouponBindNeedDesc { get; set; }

        #endregion

        /// <summary>
        /// 新版积分兑换规则
        /// </summary>
        public List<ParkBonusRules> ParkBonusRulesList { get; set; }

        /// <summary>
        /// 新版积分 绑定按钮
        /// </summary>
        public bool IsBonusBindNeed { get; set; }
        /// <summary>
        /// 新版积分 未绑定描述
        /// </summary>
        public string BonusBindNeedDesc { get; set; }
        /// <summary>
        /// 新版积分pro 绑定按钮
        /// </summary>
        public bool IsBonusProBindNeed { get; set; }
        /// <summary>
        /// 版积分pro 未绑定描述
        /// </summary>
        public string BonusProBindNeedDesc { get; set; }

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        public string MallCode { get; set; }

        /// <summary>
        /// 是否支持0元支付中心创建订单
        /// </summary>
        public bool IsSupportZeroPay { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Park()
        {
            CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //FloorConfigList = new List<ParkFloorConfig>();
            ParkBonusRulesList = new List<ParkBonusRules>();
            ParkingButtonList = new List<ParkingButton>();
            Templates = new List<ParkPageTemplate>();
            MallAllowances = new List<MallAllowance>();
            MemberRights = new List<MemberRight>();
            OfflineDeductionTypes = new List<DeductionType>();
            PaymentSupportTypes = new List<PaymentSupporType>(); //默认初始化空集合            
            IsForInvoice = false; //默认关掉申请发票开关
            IsHideVacancy = false; //默认不隐藏剩余车位数
            IsHaveMallAllowance = false; //默认不具有商场补贴
            IsHaveThirdPrivilege = false;//默认不具有第三方优惠
            DelayTime = 15;
            BonusConvertUnit = 1;
            BaseBonusConvertUnit = 1;
            PaymentStyle = 0;
            BonusConvertRules = 1;
            CouponUseNumber = 1;
            CouponUseNumberEveryTime = 1;
            IsShowParkLocation = false;
            IsShowCarBindGuide = false;//是否显示引导绑车弹窗，默认否
        }
    }
}
