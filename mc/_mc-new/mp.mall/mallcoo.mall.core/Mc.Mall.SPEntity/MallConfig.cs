using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 标准版商场配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallConfig : IAutoIncr<long>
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
        /// 产品包类型
        /// </summary>
        public long ProductPackageID { get; set; }
        /// <summary>
        /// 产品包类型Code
        /// </summary>
        public string ProductPackageCode { get; set; }
        /// <summary>
        /// 模块ID
        /// </summary>
        public List<ProductModule> ProductModuleList { get; set; }

        /// <summary>
        /// 是否有街区
        /// </summary>
        public bool IsHaveBlock { get; set; }

        /// <summary>
        /// 是否使用街区地图
        /// </summary>
        public bool IsUseBlockMap { get; set; }


        #region 是否开启评论
        /// <summary>
        /// 是否开启评论
        /// </summary>
        public bool IsComment { get; set; }

        #endregion

        #region 是否开启猫管家登录手机号验证
        /// <summary>
        /// 是否开启猫管家登录手机号验证
        /// </summary>
        public bool IsCheckPhoneForLogin { get; set; }

        #endregion

        #region 核销口令

        /// <summary>
        /// 是否开启核销口令
        /// </summary>
        public bool HasPasswordForVerify;

        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        public string PasswordForVerify;

        #endregion

        #region 地图
        /// <summary>
        /// 是否有路径规划
        /// </summary>
        public bool IsHaveMapRoute { get; set; }

        /// <summary>
        /// 是否支持室内定位（web）
        /// </summary>
        public bool IsSupWebNavi { get; set; }
        #endregion

        #region 其他
        /// <summary>
        /// 合同信息
        /// </summary>
        public string Contract { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        #endregion

        #region 消费积分设置
        /// <summary>
        /// 消费后?天内可兑积分(默认7)
        /// </summary>
        public int ConsumeDay { get; set; }
        /// <summary>
        /// 自助积分页提示文案
        /// </summary>
        public string ConsumeDesc { get; set; }
        /// <summary>
        /// 消费时间限制检验(不填默认2天,即消费时间大于当前时间两天之内可积分)
        /// </summary>
        public int? ConsumeDayAfter { get; set; }
        #endregion

        /// <summary>
        /// 是否集团商场
        /// </summary>
        public bool IsGroup { get; set; }

        /// <summary>
        /// 注册是否需要图形验证码
        /// </summary>
        public bool IsRegVerifiCode { get; set; }

        #region 自助积分配置
        /// <summary>
        /// 是否扫码积分
        /// </summary>
        public bool IsScanBonus { get; set; }

        /// <summary>
        /// 拍照积分
        /// </summary>
        public bool IsPhotoBonus { get; set; }
        #endregion
        /// <summary>
        /// 自助积分指南
        /// </summary>
        public string BonusGuide { get; set; }
        /// <summary>
        /// 自助积分分页中间文案
        /// </summary>
        public string ConsumeCenterDesc { get; set; }
        /// <summary>
        /// 自助积分分页中间文案超链接地址
        /// </summary>
        public string ConsumeCenterDescURL { get; set; }
        /// <summary>
        /// 引导文案
        /// </summary>
        public string GuideCopy { get; set; }
        #region 拍照积分配置
        /// <summary>
        /// 用户上传时是否填写资料
        /// </summary>
        public bool IsUserInfo { get; set; }
        /// <summary>
        /// 拍照积分资料信息
        /// </summary>
        public List<PosTicketBonusData> PosTicketBonusDataList { get; set; }
        /// <summary>
        /// 是否上传多张图片
        /// </summary>
        public bool IsManyPhoto { get; set; }
        /// <summary>
        /// 上传多张图片类型（0:走默认配置；1:区间配置）
        /// </summary>
        public int ManyPhotoType { get; set; }
        /// <summary>
        /// 上传图片最小数量
        /// </summary>
        public int ManyPhotoMinNumber { get; set; }
        /// <summary>
        /// 上传图片最大数量
        /// </summary>
        public int ManyPhotoMaxNumber { get; set; }
        /// <summary>
        /// 上传图片数量
        /// </summary>
        public int PhotoNumber { get; set; }
        /// <summary>
        /// 拍照积分页底部提示文案
        /// </summary>
        public string PosTicketBonusBottomDesc { get; set; }
        /// <summary>
        /// 是否支持小票识别
        /// </summary>
        public bool IsOpenInvoiceDiscern { get; set; }
        /// <summary>
        /// 小票识别结果自动通过
        /// </summary>
        [Obsolete("字段废弃")]
        public bool IsInvoiceAutomaticPass { get; set; }
        /// <summary>
        /// 小票阈值集合
        /// </summary>
        public List<InvoiceThresholdData> InvoiceThresholdData { get; set; }
        /// <summary>
        /// 消费时间阈值置信度
        /// </summary>
        public int TradeTimeConfidence { get; set; }
        /// <summary>
        /// 消费金额阈值置信度
        /// </summary>
        public int AmountConfidence { get; set; }
        /// <summary>
        /// 商户阈值置信度
        /// </summary>
        public int ShopConfidence { get; set; }
        /// <summary>
        /// 交易流水号阈值置信度
        /// </summary>
        public int SerialNoConfidence { get; set; }
        /// <summary>
        /// POS机号阈值置信度
        /// </summary>
        public int DeviceIDConfidence { get; set; }
        /// <summary>
        /// 支付方式阈值置信度
        /// </summary>
        public int PayTypeConfidence { get; set; }
        /// <summary>
        /// 是否猫酷众包审核
        /// </summary>
        public bool IsMallcooOutSource { get; set; }
        /// <summary>
        /// 不参与拍照积分商户集合
        /// </summary>
        public List<long> NotPosTicketBonusShopList { get; set; }
        /// <summary>
        /// 是否不显示小票识别结果(默认显示)
        /// </summary>
        public bool IsNotShowReceiptDiscernResult { get; set; }
        /// <summary>
        /// 是否商场侧进阶规则隐藏(默认显示)
        /// </summary>
        public bool IsHideMallAdvanceRule { get; set; }
        /// <summary>
        /// 是否商场侧拍照积分url导出隐藏(默认显示)
        /// </summary>
        public bool IsHidePosTicketBonusUrlExport { get; set; }
        #endregion

        /// <summary>
        /// 允许更换手机号
        /// </summary>
        public bool IsAllowChangeMobile { get; set; }
        /// <summary>
        /// 允许切换账号
        /// </summary>
        public bool IsChangeAccount { get; set; }

        #region 积分引导开卡
        /// <summary>
        /// 允许积分引导开卡
        /// </summary>
        public bool IsBonusGuideOpencard { get; set; }
        /// <summary>
        /// 积分引导开卡 ?天内
        /// </summary>
        public int BonusGuideOpencardDay { get; set; }
        #endregion

        #region CRM支持的平台方
        /// <summary>
        /// CRM支持的平台方
        /// </summary>
        public List<SNSType> CRMSNSTypeList { get; set; }
        /// <summary>
        /// 阿里商圈ID
        /// </summary>
        public string AliMallID { get; set; }
        /// <summary>
        /// 支付宝平台类型(口碑：1，支付宝云Mall：2)
        /// </summary>
        public List<int> AliPaySNSTypeList { get; set; }
        /// <summary>
        /// 口碑工单ID（用以查询申请工单状态）
        /// </summary>
        public string KouBeiOrderFlowID { get; set; }
        #endregion

        #region 商户排序List
        /// <summary>
        /// 商户排序List
        /// </summary>
        [Obsolete]
        public List<ShopCollate> ShopSortList { get; set; }
        public List<ShopCollate> ShopCollateList { get; set; }
        #endregion

        #region Content项目

        /// <summary>
        /// 遮罩广告-是否开启
        /// </summary>
        public bool IsOpenAdsMask { get; set; }

        /// <summary>
        /// 浮动广告-是否开启
        /// </summary>
        public bool IsOpenAdsFloat { get; set; }


        /// <summary>
        /// 销售数据-上报数据是否需要审核
        /// </summary>
        public bool IsSaleDataNeedApprove { get; set; }

        /// <summary>
        /// 销售数据-是否必须上传单据图片
        /// </summary>
        public bool IsSaleDataNeedPhoto { get; set; }

        /// <summary>
        /// 销售数据-是否应用商户组别配置
        /// </summary>
        public bool IsSalesShopGroup { get; set; }

        /// <summary>
        /// 销售数据-是否上报营业时间
        /// </summary>
        public bool IsBusinessHours { get; set; }

        #endregion

        #region 积分

        /// <summary>
        /// 积分金额换算比例配置
        /// </summary>
        public int ActivityBonusScaler;

        #endregion

        #region 是否支持国际手机号
        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        public bool IsInternationalMobileNumber { get; set; }
        /// <summary>
        /// 国际手机代码ID集合
        /// </summary>
        public List<long> InternationalMobileIDList { get; set; }
        #endregion

        #region 人脸识别配置
        /// <summary>
        /// 人脸识别商场
        /// </summary>
        public FaceBaseVendorType FaceBaseVendorType { get; set; }
        #endregion

        #region 更新字段
        /// <summary>
        ///更新时间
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

        #region Logo墙相关配置
        /// <summary>
        /// 是否开启推荐商户
        /// </summary>
        public bool IsBranWallEnable;

        /// <summary>
        /// 栏位标题图片
        /// </summary>
        public string BranWallPhoto;

        /// <summary>
        /// 推荐商户列表
        /// </summary>
        public List<long> RecommendShopList;

        /// <summary>
        /// 商户列表排列样式 1|通用列表  2|品牌墙
        /// </summary>
        public ShopListDisplayType ShopListDisplayType;

        #endregion

        #region 第三方授权登录
        /// <summary>
        /// 第三方授权登录
        /// </summary>
        public List<int> OauthLogin { get; set; }
        #endregion

        /// <summary>
        /// 小票强单号商户集合
        /// </summary>
        public List<long> StrongSerialNumberShopList { get; set; }

        /// <summary>
        /// 是否开启客服台积分超上限（客服台积分参与超上限管理）
        /// </summary>
        public bool IsOpenCsTicketBonusAboveLimit { get; set; }
        /// <summary>
        /// 是否开启客服台积分AI小票识别
        /// </summary>
        public bool IsOpenCsTicketBonusReceiptDiscern { get; set; }
        /// <summary>
        /// 多用户积分判重模式商户
        /// </summary>
        public List<long> UsersJudgedRepeatShopList { get; set; }
        /// <summary>
        /// 是否开启查询用户积分记录-暂时客服台积分使用
        /// </summary>
        public bool IsOpenGetUserBonusHistory { get; set; }
        /// <summary>
        /// 是否开启客服台积分金额上限需上传图片
        /// </summary>
        public bool IsCsTicketBonusAboveAmountUploadImage { get; set; }
        /// <summary>
        /// 客服台积分金额上限
        /// </summary>
        public double CsTicketBonusAboveAmount { get; set; }

        public MallConfig()
        {
            IsComment = true;
            IsGroup = false;
            ConsumeDay = 7;
            IsOpenAdsMask = false;
            IsRegVerifiCode = true;
            IsAllowChangeMobile = false;
            IsChangeAccount = false;
            IsBonusGuideOpencard = false;
            IsUseBlockMap = false;
            IsOpenAdsFloat = false;
            IsSaleDataNeedApprove = false;
            IsSaleDataNeedPhoto = false;
            IsSalesShopGroup = false;
            IsBusinessHours = false;
            //默认为猫酷标准版
            ProductPackageID = 1;
            ProductPackageCode = "mallcooStandard";

            #region 初始化用户填写资料信息
            List<PosTicketBonusData> list = new List<PosTicketBonusData>()
            {
                new PosTicketBonusData()
                {
                    Name="消费商户",
                    ShowName="消费商户",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="消费金额",
                    ShowName="消费金额",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="消费时间",
                    ShowName="消费时间",
                    IsRequired=true,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="POS机号",
                    ShowName="POS机号",
                    IsRequired=false,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="交易单号",
                    ShowName="交易单号",
                    IsRequired=false,
                    IsShow=true
                },
                new PosTicketBonusData()
                {
                    Name="附加1",
                    ShowName="附加1",
                    IsRequired=false,
                    IsShow=false
                },
                new PosTicketBonusData()
                {
                    Name="附加2",
                    ShowName="附加2",
                    IsRequired=false,
                    IsShow=false
                },
                new PosTicketBonusData()
                {
                    Name="支付方式",
                    ShowName="支付方式",
                    IsRequired=false,
                    IsShow=false
                }
            };
            PosTicketBonusDataList = list;
            PosTicketBonusBottomDesc = "您填写的资料越全，审批速度越快哟";
            PhotoNumber = 2;
            #endregion

            AliPaySNSTypeList = new List<int>() { 1 };
            ShopListDisplayType = ShopListDisplayType.NormalList;
            IsOpenCsTicketBonusAboveLimit = true;
        }

    }

    /// <summary>
    /// 商户排序
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopCollate
    {
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }
        /// <summary>
        /// 对应Enum.ShopSort
        /// </summary>
        public Enum.ShopSort ShopSort { get; set; }

        /// <summary>
        /// 排序名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 拍照积分资料信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PosTicketBonusData
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 前端显示名称
        /// </summary>
        public string ShowName { get; set; }
        /// <summary>
        /// 是否必填
        /// </summary>
        public bool IsRequired { get; set; }
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool IsShow { get; set; }
    }


    /// <summary>
    /// 该类只是传数据用的,
    /// </summary>
    public class MallReq
    {
        public long ID { get; set; }
        public long? MallID { get; set; }

        public bool IsScanBonus { get; set; }

        public bool IsPhotoBonus { get; set; }

        public string BonusGuide { get; set; }
        public string ConsumeCenterDesc { get; set; }
        public string ConsumeCenterDescURL { get; set; }

        public string ConsumeDesc { get; set; }
        public int ConsumeDay { get; set; }

        /// <summary>
        /// 引导文案
        /// </summary>
        public string GuideCopy { get; set; }

        public bool IsBonusGuideOpencard { get; set; }
        public int BonusGuideOpencardDay { get; set; }

        #region 拍照积分配置
        /// <summary>
        /// 用户上传时是否填写资料
        /// </summary>
        public bool IsUserInfo { get; set; }
        /// <summary>
        /// 拍照积分资料信息
        /// </summary>
        public List<PosTicketBonusData> PosTicketBonusDataList { get; set; }
        /// <summary>
        /// 是否上传多张图片
        /// </summary>
        public bool IsManyPhoto { get; set; }
        /// <summary>
        /// 上传多张图片类型（0:走默认配置；1:区间配置）
        /// </summary>
        public int ManyPhotoType { get; set; }
        /// <summary>
        /// 上传图片最小数量
        /// </summary>
        public int ManyPhotoMinNumber { get; set; }
        /// <summary>
        /// 上传图片最大数量
        /// </summary>
        public int ManyPhotoMaxNumber { get; set; }
        /// <summary>
        /// 上传图片数量
        /// </summary>
        public int PhotoNumber { get; set; }
        /// <summary>
        /// 拍照积分页底部提示文案
        /// </summary>
        public string PosTicketBonusBottomDesc { get; set; }
        /// <summary>
        /// 不参与拍照积分商户集合
        /// </summary>
        public List<long> NotPosTicketBonusShopList { get; set; }
        #endregion
        /// <summary>
        /// 提交保存类型（1:基础设置，2:积分有效期设置，3:拍照积分设置）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 是否开启查询用户积分记录-暂时客服台积分使用
        /// </summary>
        public bool IsOpenGetUserBonusHistory { get; set; }
        /// <summary>
        /// 是否开启客服台积分金额上限需上传图片
        /// </summary>
        public bool IsCsTicketBonusAboveAmountUploadImage { get; set; }
        /// <summary>
        /// 客服台积分金额上限
        /// </summary>
        public double CsTicketBonusAboveAmount { get; set; }
    }
    public class AdvancedBonusConfigRequest
    {

        public long ID { get; set; }
        public long? MallID { get; set; }
        /// <summary>
        /// 是否支持小票识别
        /// </summary>
        public bool IsOpenInvoiceDiscern { get; set; }
        /// <summary>
        /// 是否猫酷众包审核
        /// </summary>
        public bool IsMallcooOutSource { get; set; }
        /// <summary>
        /// 小票识别结果自动通过
        /// </summary>
        public bool IsInvoiceAutomaticPass { get; set; }
        /// <summary>
        /// 消费时间阈值置信度
        /// </summary>
        public int TradeTimeConfidence { get; set; }
        /// <summary>
        /// 消费金额阈值置信度
        /// </summary>
        public int AmountConfidence { get; set; }
        /// <summary>
        /// 商户阈值置信度
        /// </summary>
        public int ShopConfidence { get; set; }
        /// <summary>
        /// 交易流水号阈值置信度
        /// </summary>
        public int SerialNoConfidence { get; set; }
        /// <summary>
        /// POS机号阈值置信度
        /// </summary>
        public int DeviceIDConfidence { get; set; }
        /// <summary>
        /// 支付方式阈值置信度
        /// </summary>
        public int PayTypeConfidence { get; set; }
    }
    /// <summary>
    /// 小票阈值
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InvoiceThresholdData
    {
        /// <summary>
        /// 字段类型
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 置信度
        /// </summary>
        public int Confidence { get; set; }
    }
}
