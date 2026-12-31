package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.HashSet;

/**
 * 券模板 新增/编辑 信息确认Model
 */
@Data
public class RuleEditVerifyModel {

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券类型描述
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "卡券类型描述")
    private String typeDesc;

    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private Double singleCosts=0d;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private Double discountAmount;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline="";

    /**
     * 券有效期描述
     */
    @JsonProperty("IndateDesc")
    @Schema(description = "券有效期描述")
    private String indateDesc;

    /**
     * 库存总数描述
     */
    @JsonProperty("StoreCountDesc")
    @Schema(description = "库存总数描述")
    private String storeCountDesc;

    /**
     * 核销方描述
     */
    @JsonProperty("VerificationDesc")
    @Schema(description = "核销方描述")
    private String verificationDesc;

    /**
     * 是否开启口令验证
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证")
    private Boolean isPwdForVerify=false;

    /**
     * 是否开启口令验证描述
     */
    @JsonProperty("IsPwdForVerifyDesc")
    @Schema(description = "是否开启口令验证描述")
    private String isPwdForVerifyDesc;

    /**
     * 操作提示
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示")
    private String operationTips;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 是否第三方券描述
     */
    @JsonProperty("IsThirdVCodeDesc")
    @Schema(description = "是否第三方券描述")
    private String isThirdVCodeDesc;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场Logo
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo")
    private String mallLogo;

    /**
     * 停车券优惠说明描述
     */
    @JsonProperty("InsteadDesc")
    @Schema(description = "停车券优惠说明描述")
    private String insteadDesc;

    /**
     * 兑换说明
     */
    @JsonProperty("ExchangeInfo")
    @Schema(description = "兑换说明")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @JsonProperty("YouHuiInfo")
    @Schema(description = "优惠说明")
    private String youHuiInfo;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private Double subsidy=0d;

    /**
     * 展示类型
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 券码展示类型描述
     */
    @JsonProperty("ShowTypeDesc")
    @Schema(description = "券码展示类型描述")
    private String showTypeDesc;

    /**
     * 可用星期描述
     */
    @JsonProperty("WeekDesc")
    @Schema(description = "可用星期描述")
    private String weekDesc;

    /**
     * 可用时段描述集合（注：原始数据中会根据星期重复记录）
     */
    @JsonProperty("DPTDescList")
    @Schema(description = "可用时段描述集合（注：原始数据中会根据星期重复记录）")
    private HashSet<String> dptDescList;

    /**
     * 券适用业务描述
     */
    @JsonProperty("ApplyChannelDesc")
    @Schema(description = "券适用业务描述")
    private String applyChannelDesc;

    /**
     * 券适用商场描述
     */
    @JsonProperty("JoinMallDesc")
    @Schema(description = "券适用商场描述")
    private String joinMallDesc;

    /**
     * 券优惠金额补差描述
     */
    @JsonProperty("IsCompensationDesc")
    @Schema(description = "券优惠金额补差描述")
    private String isCompensationDesc;

    /**
     * 是否支持转赠描述
     */
    @JsonProperty("IsDonationDesc")
    @Schema(description = "是否支持转赠描述")
    private String isDonationDesc;

    /**
     * 可转赠次数描述
     */
    @JsonProperty("DonationCountDesc")
    @Schema(description = "可转赠次数描述")
    private String donationCountDesc="";

    /**
     * 补贴比例配置说明
     */
    @JsonProperty("CompenScaleDesc")
    @Schema(description = "补贴比例配置说明")
    private String compenScaleDesc;

    /**
     * 券激活状态
     * <p>枚举类型: ActiveStatus</p>
     */
    @JsonProperty("ActiveStatus")
    @Schema(description = "券激活状态")
    private Integer activeStatus;

    /**
     * 券使用范围设置说明
     */
    @JsonProperty("UseDistDesc")
    @Schema(description = "券使用范围设置说明")
    private String useDistDesc;

    /**
     * 消息提醒设置说明
     */
    @JsonProperty("MsgDesc")
    @Schema(description = "消息提醒设置说明")
    private String msgDesc;

    /**
     * 跳转按钮说明
     */
    @JsonProperty("JumpButtonDesc")
    @Schema(description = "跳转按钮说明")
    private String jumpButtonDesc;
}
