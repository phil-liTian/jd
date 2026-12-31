package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取当前用户的指定一张卡券详细信息 出参
 */
@Data
@Schema(description = "获取当前用户的指定一张卡券详细信息 出参")
public class GetCVIDetailByIDAndUserModel implements Serializable {

    private static final long serialVersionUID = 1L;

    //region 券模板表数据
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
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

    /**
     * 卡券颜色
     */
    @JsonProperty("Color")
    @Schema(description = "卡券颜色")
    private String color;

    /**
     * 减免金额【代金券专用】
     */
    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private BigDecimal reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private BigDecimal deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private BigDecimal discountAmount;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 封面图片
     */
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片")
    private String coverImage;

    /**
     * 图文介绍
     */
    @JsonProperty("GraphicDescList")
    @Schema(description = "图文介绍")
    private List<com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GraphicDesc> graphicDescList;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 商务服务集合
     */
    @JsonProperty("BusineServiceList")
    @Schema(description = "商务服务集合")
    private List<Long> busineServiceList;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    /**
     * 用户是否可以分享领券链接
     */
    @JsonProperty("IsShareLQLink")
    @Schema(description = "用户是否可以分享领券链接")
    private Boolean isShareLQLink;

    /**
     * 用户领券后是否可以转赠其他好友
     */
    @JsonProperty("IsDonationUser")
    @Schema(description = "用户领券后是否可以转赠其他好友")
    private Boolean isDonationUser;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]")
    private Boolean isPwdForVerify;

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

    //region 停车券专用字段
    /**
     * 抵用金额(元)【停车券专用】
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)【停车券专用】")
    private BigDecimal insteadMoney;

    /**
     * 抵消时常(分钟)【停车券专用】
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)【停车券专用】")
    private Long insteadTime;
    //endregion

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
     * 单张补贴【元】
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴【元】")
    private BigDecimal subsidy;

    /**
     * 展示类型
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 是否需要校验使用者手机
     */
    @JsonProperty("IsVerifyPhone")
    @Schema(description = "是否需要校验使用者手机")
    private Boolean isVerifyPhone;

    /**
     * 场次信息【场次券专用】
     */
    @JsonProperty("EntranceVoucherInfo")
    @Schema(description = "场次信息【场次券专用】")
    private String entranceVoucherInfo;
    //endregion

    //region 券表数据
    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private Long id;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券类型名称
     */
    @JsonProperty("TypeName")
    @Schema(description = "卡券类型名称")
    private String typeName;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    @Schema(description = "核销商户ID")
    private Long operatorShopID;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 券码生成 条码 或 二维码 展示的地址
     */
    @JsonProperty("VCodeUrl")
    @Schema(description = "券码生成 条码 或 二维码 展示的地址")
    private String vCodeUrl;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 领取时间
     */
    @JsonProperty("ReceiveTime")
    @Schema(description = "领取时间")
    private LocalDateTime receiveTime;

    /**
     * 投放券模板ID【不得传输到客户端存储】
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放券模板ID【不得传输到客户端存储】")
    private Long picmid;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 券简介
     */
    @JsonProperty("CouponDesc")
    @Schema(description = "券简介")
    private String couponDesc;

    /**
     * 有效期开始时间描述【老，兼容小程序老版写法】
     */
    @JsonProperty("ValidityPeriodStartDesc")
    @Schema(description = "有效期开始时间描述【老，兼容小程序老版写法】")
    private String validityPeriodStartDesc;

    /**
     * 有效期截止时间描述【老，兼容小程序老版写法】
     */
    @JsonProperty("ValidityPeriodEndDesc")
    @Schema(description = "有效期截止时间描述【老，兼容小程序老版写法】")
    private String validityPeriodEndDesc;

    /**
     * 有效期开始时间描述【新】
     */
    @JsonProperty("ValidityPeriodStartDescNew")
    @Schema(description = "有效期开始时间描述【新】")
    private String validityPeriodStartDescNew;

    /**
     * 有效期截止时间描述【新】
     */
    @JsonProperty("ValidityPeriodEndDescNew")
    @Schema(description = "有效期截止时间描述【新】")
    private String validityPeriodEndDescNew;

    /**
     * 有效期完整描述（未使用）
     */
    @JsonProperty("ValidityPeriodDesc")
    @Schema(description = "有效期完整描述（未使用）")
    private String validityPeriodDesc;

    /**
     * 过期时间描述
     */
    @JsonProperty("OverdueTimeDesc")
    @Schema(description = "过期时间描述")
    private String overdueTimeDesc;

    /**
     * 核销时间描述
     */
    @JsonProperty("OperatorTimeDesc")
    @Schema(description = "核销时间描述")
    private String operatorTimeDesc;

    /**
     * 可用时段描述
     */
    @JsonProperty("PartTimeDesc")
    @Schema(description = "可用时段描述")
    private String partTimeDesc;
    //endregion

    //region 券适用业务
    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @JsonProperty("IsAllApplyBusiness")
    @Schema(description = "是否全部业务都支持（true：全部业务都支持核销）")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ApplyChannelList")
    @Schema(description = "支持核销的业务渠道集合")
    private List<Integer> applyChannelList;
    //endregion

    /**
     * 券Logo集合
     */
    @JsonProperty("LogoList")
    @Schema(description = "券Logo集合")
    private List<String> logoList;

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     */
    @JsonProperty("IsPartTimeUse")
    @Schema(description = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）")
    private Boolean isPartTimeUse;
}
