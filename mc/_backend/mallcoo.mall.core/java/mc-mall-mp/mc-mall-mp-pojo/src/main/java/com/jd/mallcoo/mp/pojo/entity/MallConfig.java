package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 标准版商场配置
 */
@Data
@Document(collection = "MallConfig")
public class MallConfig implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 产品包类型
     */
    @Field("ProductPackageID")
    private Long productPackageID;

    /**
     * 产品包类型Code
     */
    @Field("ProductPackageCode")
    private String productPackageCode;

    /**
     * 模块ID列表
     */
    @Field("ProductModuleList")
    private List<ProductModule> productModuleList;

    /**
     * 是否有街区
     */
    @Field("IsHaveBlock")
    private Boolean isHaveBlock;

    /**
     * 是否使用街区地图
     */
    @Field("IsUseBlockMap")
    private Boolean isUseBlockMap;

    /**
     * 是否开启评论
     */
    @Field("IsComment")
    private Boolean isComment;

    /**
     * 是否开启猫管家登录手机号验证
     */
    @Field("IsCheckPhoneForLogin")
    private Boolean isCheckPhoneForLogin;

    /**
     * 是否开启核销口令
     */
    @Field("HasPasswordForVerify")
    private Boolean hasPasswordForVerify;

    /**
     * 核销口令(不可重复,字母加数字，最多12个)
     */
    @Field("PasswordForVerify")
    private String passwordForVerify;

    /**
     * 是否有路径规划
     */
    @Field("IsHaveMapRoute")
    private Boolean isHaveMapRoute;

    /**
     * 是否支持室内定位（web）
     */
    @Field("IsSupWebNavi")
    private Boolean isSupWebNavi;

    /**
     * 合同信息
     */
    @Field("Contract")
    private String contract;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    /**
     * 消费后?天内可兑积分(默认7)
     */
    @Field("ConsumeDay")
    private Integer consumeDay;

    /**
     * 自助积分页提示文案
     */
    @Field("ConsumeDesc")
    private String consumeDesc;

    /**
     * 消费时间限制检验(不填默认2天,即消费时间大于当前时间两天之内可积分)
     */
    @Field("ConsumeDayAfter")
    private Integer consumeDayAfter;

    /**
     * 是否集团商场
     */
    @Field("IsGroup")
    private Boolean isGroup;

    /**
     * 注册是否需要图形验证码
     */
    @Field("IsRegVerifiCode")
    private Boolean isRegVerifiCode;

    /**
     * 是否扫码积分
     */
    @Field("IsScanBonus")
    private Boolean isScanBonus;

    /**
     * 拍照积分
     */
    @Field("IsPhotoBonus")
    private Boolean isPhotoBonus;

    /**
     * 自助积分指南
     */
    @Field("BonusGuide")
    private String bonusGuide;

    /**
     * 自助积分分页中间文案
     */
    @Field("ConsumeCenterDesc")
    private String consumeCenterDesc;

    /**
     * 自助积分分页中间文案超链接地址
     */
    @Field("ConsumeCenterDescURL")
    private String consumeCenterDescURL;

    /**
     * 引导文案
     */
    @Field("GuideCopy")
    private String guideCopy;

    /**
     * 用户上传时是否填写资料
     */
    @Field("IsUserInfo")
    private Boolean isUserInfo;

    /**
     * 拍照积分资料信息
     */
    @Field("PosTicketBonusDataList")
    private List<PosTicketBonusData> posTicketBonusDataList;

    /**
     * 是否上传多张图片
     */
    @Field("IsManyPhoto")
    private Boolean isManyPhoto;

    /**
     * 上传多张图片类型（0:走默认配置；1:区间配置）
     */
    @Field("ManyPhotoType")
    private Integer manyPhotoType;

    /**
     * 上传图片最小数量
     */
    @Field("ManyPhotoMinNumber")
    private Integer manyPhotoMinNumber;

    /**
     * 上传图片最大数量
     */
    @Field("ManyPhotoMaxNumber")
    private Integer manyPhotoMaxNumber;

    /**
     * 上传图片数量
     */
    @Field("PhotoNumber")
    private Integer photoNumber;

    /**
     * 拍照积分页底部提示文案
     */
    @Field("PosTicketBonusBottomDesc")
    private String posTicketBonusBottomDesc;

    /**
     * 是否支持小票识别
     */
    @Field("IsOpenInvoiceDiscern")
    private Boolean isOpenInvoiceDiscern;

    /**
     * 小票识别结果自动通过（字段废弃）
     */
    @Field("IsInvoiceAutomaticPass")
    private Boolean isInvoiceAutomaticPass;

    /**
     * 小票阈值集合
     */
    @Field("InvoiceThresholdData")
    private List<InvoiceThresholdData> invoiceThresholdData;

    /**
     * 消费时间阈值置信度
     */
    @Field("TradeTimeConfidence")
    private Integer tradeTimeConfidence;

    /**
     * 消费金额阈值置信度
     */
    @Field("AmountConfidence")
    private Integer amountConfidence;

    /**
     * 商户阈值置信度
     */
    @Field("ShopConfidence")
    private Integer shopConfidence;

    /**
     * 交易流水号阈值置信度
     */
    @Field("SerialNoConfidence")
    private Integer serialNoConfidence;

    /**
     * POS机号阈值置信度
     */
    @Field("DeviceIDConfidence")
    private Integer deviceIDConfidence;

    /**
     * 支付方式阈值置信度
     */
    @Field("PayTypeConfidence")
    private Integer payTypeConfidence;

    /**
     * 是否猫酷众包审核
     */
    @Field("IsMallcooOutSource")
    private Boolean isMallcooOutSource;

    /**
     * 不参与拍照积分商户集合
     */
    @Field("NotPosTicketBonusShopList")
    private List<Long> notPosTicketBonusShopList;

    /**
     * 是否不显示小票识别结果(默认显示)
     */
    @Field("IsNotShowReceiptDiscernResult")
    private Boolean isNotShowReceiptDiscernResult;

    /**
     * 是否商场侧进阶规则隐藏(默认显示)
     */
    @Field("IsHideMallAdvanceRule")
    private Boolean isHideMallAdvanceRule;

    /**
     * 是否商场侧拍照积分url导出隐藏(默认显示)
     */
    @Field("IsHidePosTicketBonusUrlExport")
    private Boolean isHidePosTicketBonusUrlExport;

    /**
     * 允许更换手机号
     */
    @Field("IsAllowChangeMobile")
    private Boolean isAllowChangeMobile;

    /**
     * 允许切换账号
     */
    @Field("IsChangeAccount")
    private Boolean isChangeAccount;

    /**
     * 允许积分引导开卡
     */
    @Field("IsBonusGuideOpencard")
    private Boolean isBonusGuideOpencard;

    /**
     * 积分引导开卡 ?天内
     */
    @Field("BonusGuideOpencardDay")
    private Integer bonusGuideOpencardDay;

    /**
     * CRM支持的平台方
     */
    @Field("CRMSNSTypeList")
    private List<Integer> crmSNSTypeList;

    /**
     * 阿里商圈ID
     */
    @Field("AliMallID")
    private String aliMallID;

    /**
     * 支付宝平台类型(口碑：1，支付宝云Mall：2)
     */
    @Field("AliPaySNSTypeList")
    private List<Integer> aliPaySNSTypeList;

    /**
     * 口碑工单ID（用以查询申请工单状态）
     */
    @Field("KouBeiOrderFlowID")
    private String kouBeiOrderFlowID;

    /**
     * 商户排序列表（已废弃）
     */
    @Field("ShopSortList")
    private List<ShopCollate> shopSortList;

    /**
     * 商户整理列表
     */
    @Field("ShopCollateList")
    private List<ShopCollate> shopCollateList;

    /**
     * 遮罩广告-是否开启
     */
    @Field("IsOpenAdsMask")
    private Boolean isOpenAdsMask;

    /**
     * 浮动广告-是否开启
     */
    @Field("IsOpenAdsFloat")
    private Boolean isOpenAdsFloat;

    /**
     * 销售数据-上报数据是否需要审核
     */
    @Field("IsSaleDataNeedApprove")
    private Boolean isSaleDataNeedApprove;

    /**
     * 销售数据-是否必须上传单据图片
     */
    @Field("IsSaleDataNeedPhoto")
    private Boolean isSaleDataNeedPhoto;

    /**
     * 销售数据-是否应用商户组别配置
     */
    @Field("IsSalesShopGroup")
    private Boolean isSalesShopGroup;

    /**
     * 销售数据-是否上报营业时间
     */
    @Field("IsBusinessHours")
    private Boolean isBusinessHours;

    /**
     * 积分金额换算比例配置
     */
    @Field("ActivityBonusScaler")
    private Integer activityBonusScaler;

    /**
     * 是否支持国际手机号
     */
    @Field("IsInternationalMobileNumber")
    private Boolean isInternationalMobileNumber;

    /**
     * 国际手机代码ID集合
     */
    @Field("InternationalMobileIDList")
    private List<Long> internationalMobileIDList;

    /**
     * 人脸识别商场
     */
    @Field("FaceBaseVendorType")
    private Integer faceBaseVendorType;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 是否开启推荐商户
     */
    @Field("IsBranWallEnable")
    private Boolean isBranWallEnable;

    /**
     * 栏位标题图片
     */
    @Field("BranWallPhoto")
    private String branWallPhoto;

    /**
     * 推荐商户列表
     */
    @Field("RecommendShopList")
    private List<Long> recommendShopList;

    /**
     * 商户列表排列样式 1|通用列表  2|品牌墙
     */
    @Field("ShopListDisplayType")
    private Integer shopListDisplayType;

    /**
     * 第三方授权登录
     */
    @Field("OauthLogin")
    private List<Integer> oauthLogin;

    /**
     * 小票强单号商户集合
     */
    @Field("StrongSerialNumberShopList")
    private List<Long> strongSerialNumberShopList;

    /**
     * 是否开启客服台积分超上限（客服台积分参与超上限管理）
     */
    @Field("IsOpenCsTicketBonusAboveLimit")
    private Boolean isOpenCsTicketBonusAboveLimit;

    /**
     * 是否开启客服台积分AI小票识别
     */
    @Field("IsOpenCsTicketBonusReceiptDiscern")
    private Boolean isOpenCsTicketBonusReceiptDiscern;

    /**
     * 多用户积分判重模式商户
     */
    @Field("UsersJudgedRepeatShopList")
    private List<Long> usersJudgedRepeatShopList;

    /**
     * 是否开启查询用户积分记录-暂时客服台积分使用
     */
    @Field("IsOpenGetUserBonusHistory")
    private Boolean isOpenGetUserBonusHistory;

    /**
     * 是否开启客服台积分金额上限需上传图片
     */
    @Field("IsCsTicketBonusAboveAmountUploadImage")
    private Boolean isCsTicketBonusAboveAmountUploadImage;

    /**
     * 客服台积分金额上限
     */
    @Field("CsTicketBonusAboveAmount")
    private Double csTicketBonusAboveAmount;

    public MallConfig() {
        this.isComment = true;
        this.isGroup = false;
        this.consumeDay = 7;
        this.isOpenAdsMask = false;
        this.isRegVerifiCode = true;
        this.isAllowChangeMobile = false;
        this.isChangeAccount = false;
        this.isBonusGuideOpencard = false;
        this.isUseBlockMap = false;
        this.isOpenAdsFloat = false;
        this.isSaleDataNeedApprove = false;
        this.isSaleDataNeedPhoto = false;
        this.isSalesShopGroup = false;
        this.isBusinessHours = false;
        // 默认为猫酷标准版
        this.productPackageID = 1L;
        this.productPackageCode = "mallcooStandard";
        
        // 初始化用户填写资料信息
        List<PosTicketBonusData> list = new ArrayList<>();
        list.add(createPosTicketBonusData("消费商户", "消费商户", true, true));
        list.add(createPosTicketBonusData("消费金额", "消费金额", true, true));
        list.add(createPosTicketBonusData("消费时间", "消费时间", true, true));
        list.add(createPosTicketBonusData("POS机号", "POS机号", false, true));
        list.add(createPosTicketBonusData("交易单号", "交易单号", false, true));
        list.add(createPosTicketBonusData("附加1", "附加1", false, false));
        list.add(createPosTicketBonusData("附加2", "附加2", false, false));
        list.add(createPosTicketBonusData("支付方式", "支付方式", false, false));
        this.posTicketBonusDataList = list;
        
        this.posTicketBonusBottomDesc = "您填写的资料越全，审批速度越快哟";
        this.photoNumber = 2;
        
        this.aliPaySNSTypeList = new ArrayList<>();
        this.aliPaySNSTypeList.add(1);
        
        this.shopListDisplayType = 1; // ShopListDisplayType.NormalList
        this.isOpenCsTicketBonusAboveLimit = true;
    }

    private PosTicketBonusData createPosTicketBonusData(String name, String showName, Boolean isRequired, Boolean isShow) {
        PosTicketBonusData data = new PosTicketBonusData();
        data.setName(name);
        data.setShowName(showName);
        data.setIsRequired(isRequired);
        data.setIsShow(isShow);
        return data;
    }
}
