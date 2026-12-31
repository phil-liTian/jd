package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场配置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场配置")
public class MallConfigDTO {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ProductPackageID")
    @Schema(description = "产品包ID")
    private Long productPackageID;

    @JsonProperty("ProductPackageCode")
    @Schema(description = "产品包编码")
    private String productPackageCode;

    @JsonProperty("ProductModuleList")
    @Schema(description = "产品模块列表")
    private List<ProductModuleDTO> productModuleList;

    @JsonProperty("IsHaveBlock")
    @Schema(description = "是否有街区")
    private Boolean isHaveBlock;

    @JsonProperty("IsUseBlockMap")
    @Schema(description = "是否使用街区地图")
    private Boolean isUseBlockMap;

    @JsonProperty("IsComment")
    @Schema(description = "是否开启评论")
    private Boolean isComment;

    @JsonProperty("IsCheckPhoneForLogin")
    @Schema(description = "登录是否检查手机")
    private Boolean isCheckPhoneForLogin;

    @JsonProperty("HasPasswordForVerify")
    @Schema(description = "是否有核销密码")
    private Boolean hasPasswordForVerify;

    @JsonProperty("PasswordForVerify")
    @Schema(description = "核销密码")
    private String passwordForVerify;

    @JsonProperty("IsHaveMapRoute")
    @Schema(description = "是否有路径规划")
    private Boolean isHaveMapRoute;

    @JsonProperty("IsSupWebNavi")
    @Schema(description = "是否支持室内定位")
    private Boolean isSupWebNavi;

    @JsonProperty("Contract")
    @Schema(description = "合同信息")
    private String contract;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("ConsumeDay")
    @Schema(description = "消费后天数")
    private Integer consumeDay;

    @JsonProperty("ConsumeDesc")
    @Schema(description = "自助积分页提示文案")
    private String consumeDesc;

    @JsonProperty("ConsumeDayAfter")
    @Schema(description = "消费时间限制")
    private Integer consumeDayAfter;

    @JsonProperty("IsGroup")
    @Schema(description = "是否集团商场")
    private Boolean isGroup;

    @JsonProperty("IsRegVerifiCode")
    @Schema(description = "注册是否需要验证码")
    private Boolean isRegVerifiCode;

    @JsonProperty("IsScanBonus")
    @Schema(description = "是否扫码积分")
    private Boolean isScanBonus;

    @JsonProperty("IsPhotoBonus")
    @Schema(description = "拍照积分")
    private Boolean isPhotoBonus;

    @JsonProperty("BonusGuide")
    @Schema(description = "自助积分指南")
    private String bonusGuide;

    @JsonProperty("ConsumeCenterDesc")
    @Schema(description = "自助积分分页中间文案")
    private String consumeCenterDesc;

    @JsonProperty("ConsumeCenterDescURL")
    @Schema(description = "自助积分分页中间文案超链接地址")
    private String consumeCenterDescURL;

    @JsonProperty("GuideCopy")
    @Schema(description = "引导文案")
    private String guideCopy;

    @JsonProperty("IsUserInfo")
    @Schema(description = "用户上传时是否填写资料")
    private Boolean isUserInfo;

    @JsonProperty("PosTicketBonusDataList")
    @Schema(description = "拍照积分资料信息")
    private List<PosTicketBonusDataDTO> posTicketBonusDataList;

    @JsonProperty("IsManyPhoto")
    @Schema(description = "是否上传多张图片")
    private Boolean isManyPhoto;

    @JsonProperty("ManyPhotoType")
    @Schema(description = "上传多张图片类型")
    private Integer manyPhotoType;

    @JsonProperty("ManyPhotoMinNumber")
    @Schema(description = "上传图片最小数量")
    private Integer manyPhotoMinNumber;

    @JsonProperty("ManyPhotoMaxNumber")
    @Schema(description = "上传图片最大数量")
    private Integer manyPhotoMaxNumber;

    @JsonProperty("PhotoNumber")
    @Schema(description = "上传图片数量")
    private Integer photoNumber;

    @JsonProperty("PosTicketBonusBottomDesc")
    @Schema(description = "拍照积分页底部提示文案")
    private String posTicketBonusBottomDesc;

    @JsonProperty("IsOpenInvoiceDiscern")
    @Schema(description = "是否支持小票识别")
    private Boolean isOpenInvoiceDiscern;

    @JsonProperty("IsInvoiceAutomaticPass")
    @Schema(description = "小票识别结果自动通过")
    private Boolean isInvoiceAutomaticPass;

    @JsonProperty("InvoiceThresholdData")
    @Schema(description = "小票阈值集合")
    private List<InvoiceThresholdDataDTO> invoiceThresholdData;

    @JsonProperty("TradeTimeConfidence")
    @Schema(description = "消费时间阈值置信度")
    private Integer tradeTimeConfidence;

    @JsonProperty("AmountConfidence")
    @Schema(description = "消费金额阈值置信度")
    private Integer amountConfidence;

    @JsonProperty("ShopConfidence")
    @Schema(description = "商户阈值置信度")
    private Integer shopConfidence;

    @JsonProperty("SerialNoConfidence")
    @Schema(description = "交易流水号阈值置信度")
    private Integer serialNoConfidence;

    @JsonProperty("DeviceIDConfidence")
    @Schema(description = "POS机号阈值置信度")
    private Integer deviceIDConfidence;

    @JsonProperty("PayTypeConfidence")
    @Schema(description = "支付方式阈值置信度")
    private Integer payTypeConfidence;

    @JsonProperty("IsMallcooOutSource")
    @Schema(description = "是否猫酷众包审核")
    private Boolean isMallcooOutSource;

    @JsonProperty("NotPosTicketBonusShopList")
    @Schema(description = "不参与拍照积分商户集合")
    private List<Long> notPosTicketBonusShopList;

    @JsonProperty("IsNotShowReceiptDiscernResult")
    @Schema(description = "是否不显示小票识别结果")
    private Boolean isNotShowReceiptDiscernResult;

    @JsonProperty("IsHideMallAdvanceRule")
    @Schema(description = "是否商场侧进阶规则隐藏")
    private Boolean isHideMallAdvanceRule;

    @JsonProperty("IsHidePosTicketBonusUrlExport")
    @Schema(description = "是否商场侧拍照积分url导出隐藏")
    private Boolean isHidePosTicketBonusUrlExport;

    @JsonProperty("IsAllowChangeMobile")
    @Schema(description = "允许更换手机号")
    private Boolean isAllowChangeMobile;

    @JsonProperty("IsChangeAccount")
    @Schema(description = "允许切换账号")
    private Boolean isChangeAccount;

    @JsonProperty("IsBonusGuideOpencard")
    @Schema(description = "允许积分引导开卡")
    private Boolean isBonusGuideOpencard;

    @JsonProperty("BonusGuideOpencardDay")
    @Schema(description = "积分引导开卡天数")
    private Integer bonusGuideOpencardDay;

    @JsonProperty("CRMSNSTypeList")
    @Schema(description = "CRM支持的平台方")
    private List<Integer> crmSNSTypeList;

    @JsonProperty("AliMallID")
    @Schema(description = "阿里商圈ID")
    private String aliMallID;

    @JsonProperty("AliPaySNSTypeList")
    @Schema(description = "支付宝平台类型")
    private List<Integer> aliPaySNSTypeList;

    @JsonProperty("KouBeiOrderFlowID")
    @Schema(description = "口碑工单ID")
    private String kouBeiOrderFlowID;

    @JsonProperty("ShopSortList")
    @Schema(description = "商户排序列表")
    private List<ShopCollateDTO> shopSortList;

    @JsonProperty("ShopCollateList")
    @Schema(description = "商户整理列表")
    private List<ShopCollateDTO> shopCollateList;

    @JsonProperty("IsOpenAdsMask")
    @Schema(description = "遮罩广告是否开启")
    private Boolean isOpenAdsMask;

    @JsonProperty("IsOpenAdsFloat")
    @Schema(description = "浮动广告是否开启")
    private Boolean isOpenAdsFloat;

    @JsonProperty("IsSaleDataNeedApprove")
    @Schema(description = "销售数据是否需要审核")
    private Boolean isSaleDataNeedApprove;

    @JsonProperty("IsSaleDataNeedPhoto")
    @Schema(description = "销售数据是否必须上传单据图片")
    private Boolean isSaleDataNeedPhoto;

    @JsonProperty("IsSalesShopGroup")
    @Schema(description = "销售数据是否应用商户组别配置")
    private Boolean isSalesShopGroup;

    @JsonProperty("IsBusinessHours")
    @Schema(description = "销售数据是否上报营业时间")
    private Boolean isBusinessHours;

    @JsonProperty("ActivityBonusScaler")
    @Schema(description = "积分金额换算比例配置")
    private Integer activityBonusScaler;

    @JsonProperty("IsInternationalMobileNumber")
    @Schema(description = "是否支持国际手机号")
    private Boolean isInternationalMobileNumber;

    @JsonProperty("InternationalMobileIDList")
    @Schema(description = "国际手机代码ID集合")
    private List<Long> internationalMobileIDList;

    @JsonProperty("FaceBaseVendorType")
    @Schema(description = "人脸识别商场")
    private Integer faceBaseVendorType;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    @JsonProperty("IsBranWallEnable")
    @Schema(description = "是否开启推荐商户")
    private Boolean isBranWallEnable;

    @JsonProperty("BranWallPhoto")
    @Schema(description = "栏位标题图片")
    private String branWallPhoto;

    @JsonProperty("RecommendShopList")
    @Schema(description = "推荐商户列表")
    private List<Long> recommendShopList;

    @JsonProperty("ShopListDisplayType")
    @Schema(description = "商户列表排列样式")
    private Integer shopListDisplayType;

    @JsonProperty("OauthLogin")
    @Schema(description = "第三方授权登录")
    private List<Integer> oauthLogin;

    @JsonProperty("StrongSerialNumberShopList")
    @Schema(description = "小票强单号商户集合")
    private List<Long> strongSerialNumberShopList;

    @JsonProperty("IsOpenCsTicketBonusAboveLimit")
    @Schema(description = "是否开启客服台积分超上限")
    private Boolean isOpenCsTicketBonusAboveLimit;

    @JsonProperty("IsOpenCsTicketBonusReceiptDiscern")
    @Schema(description = "是否开启客服台积分AI小票识别")
    private Boolean isOpenCsTicketBonusReceiptDiscern;

    @JsonProperty("UsersJudgedRepeatShopList")
    @Schema(description = "多用户积分判重模式商户")
    private List<Long> usersJudgedRepeatShopList;

    @JsonProperty("IsOpenGetUserBonusHistory")
    @Schema(description = "是否开启查询用户积分记录")
    private Boolean isOpenGetUserBonusHistory;

    @JsonProperty("IsCsTicketBonusAboveAmountUploadImage")
    @Schema(description = "是否开启客服台积分金额上限需上传图片")
    private Boolean isCsTicketBonusAboveAmountUploadImage;

    @JsonProperty("CsTicketBonusAboveAmount")
    @Schema(description = "客服台积分金额上限")
    private Double csTicketBonusAboveAmount;
}