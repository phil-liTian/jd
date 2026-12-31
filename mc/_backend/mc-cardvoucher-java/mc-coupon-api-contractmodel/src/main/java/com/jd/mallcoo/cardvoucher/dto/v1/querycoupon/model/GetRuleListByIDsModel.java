package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据券模板ID集合获取对应的券模板完整信息集合 回参
 */
@Data
@Schema(description = "根据券模板ID集合获取对应的券模板完整信息集合 回参")
public class GetRuleListByIDsModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券模块的卡券模板ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模块的卡券模板ID")
    private Long ruleID;

    /**
     * 券模块的卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模块的卡券模板编号")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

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
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("Color")
    @Schema(description = "卡券颜色（已废弃）")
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
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("CoverImage")
    @Schema(description = "封面图片（已废弃）")
    private String coverImage;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 核销规则版本ID
     */
    @JsonProperty("VerifiRuleVersionID")
    @Schema(description = "核销规则版本ID")
    private Long verifiRuleVersionID;

    //region 券模板库存
    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "剩余库存")
    private Integer storeOverCount;
    //endregion

    //region 券有效期
    /**
     * 券模板有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    @Schema(description = "券模板有效期描述")
    private String validityDateDesc;

    /**
     * 有效期类别
     * <p>枚举类型: IndateType</p>
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private Integer indateType;

    //region 固定日期【IndateType.Fixed】
    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    private LocalDateTime fixedDateEnd;
    //endregion

    //region 相对有效期【多少天】【IndateType.RelativeDays】
    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    @Schema(description = "延后生效天数")
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    @Schema(description = "延后生效天数的时分秒")
    private LocalTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    @Schema(description = "有效天数的时分秒")
    private LocalTime effectiveTime;
    //endregion

    //region 相对有效期【年、月、周】【IndateType.RelativeCycle】
    /**
     * 相对有效期周期类别
     * <p>枚举类型: DateCycleType</p>
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private Integer dateCycleType;
    //endregion

    //endregion

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    /**
     * 用户是否可以分享领券链接
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("IsShareLQLink")
    @Schema(description = "用户是否可以分享领券链接（已废弃）")
    private Boolean isShareLQLink;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）（已废弃）")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     * @deprecated 已废弃，V2 中组织架构改为通用 Node 模型，请使用 UseNodeList
     */
    @Deprecated
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）（已废弃，请使用 UseNodeList）")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     * @deprecated 已废弃，V2 中组织架构改为通用 Node 模型，请使用 UseNodeList
     */
    @Deprecated
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）（已废弃，请使用 UseNodeList）")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证[如果启用了微信券体系，没有此选项]（已废弃）")
    private Boolean isPwdForVerify;

    /**
     * 操作提示
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示（已废弃）")
    private String operationTips;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 商场ID
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID（已废弃）")
    private Long mallID;

    /**
     * 商场Logo
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo（已废弃）")
    private String mallLogo;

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
     * 是否支持优惠金额补差
     * true：支持，否则不支持
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差（已废弃）")
    private Boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
     * true：开启，false：关闭
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("IsCompenScale")
    @Schema(description = "是否开启按补贴比例配置补差（已废弃）")
    private Boolean isCompenScale;

    /**
     * 展示类型
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    //region 券适用业务
    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     * @deprecated 已废弃，V2 中请使用 IsAllSendChannel / UseChannelList
     */
    @Deprecated
    @JsonProperty("IsAllApplyBusiness")
    @Schema(description = "是否全部业务都支持（已废弃，请使用 IsAllSendChannel / UseChannelList）")
    private Boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合
     * <p>枚举类型: CouponChangeChannelV2</p>
     * @deprecated 已废弃，V2 中请使用 UseChannelList
     */
    @Deprecated
    @JsonProperty("ApplyChannelList")
    @Schema(description = "支持核销的业务渠道集合（已废弃，请使用 UseChannelList）")
    private List<Integer> applyChannelList;
    //endregion

    //region 集团相关信息
    /**
     * 集团ID【集团券有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】（已废弃）")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】（已废弃）")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】（已废弃）")
    private String groupRuleNo;
    //endregion

    /**
     * 券所属层级
     * <p>枚举类型: LevelType</p>
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级（已废弃）")
    private Integer levelType;

    /**
     * 券层级创建类别
     * <p>枚举类型: CreateLevelType</p>
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("CreateLevelType")
    @Schema(description = "券层级创建类别（已废弃）")
    private Integer createLevelType;

    //region 转赠配置
    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（true：支持，false：不支持）")
    private Boolean isDonation;

    /**
     * 可转赠次数
     */
    @JsonProperty("DonationCount")
    @Schema(description = "可转赠次数")
    private Integer donationCount;
    //endregion

    //region 商户相关信息
    /**
     * 商户ID【商家券有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【商家券有值】（已废弃）")
    private Long shopID;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("ShopRuleID")
    @Schema(description = "商户券模板ID【仅商户赠与商场的券模板此列有值】（已废弃）")
    private Long shopRuleID;

    /**
     * 商户券模板编号【仅商户赠与商场的券模板此列有值】
     * @deprecated 已废弃
     */
    @Deprecated
    @JsonProperty("ShopRuleNo")
    @Schema(description = "商户券模板编号【仅商户赠与商场的券模板此列有值】（已废弃）")
    private String shopRuleNo;
    //endregion

    //region 券适用业务 V2

    /**
     * 是否全部业务都支持发放（true：全部业务都支持发放）
     */
    @JsonProperty("IsAllSendChannel")
    @Schema(description = "是否全部业务都支持发放（true：全部业务都支持发放）")
    private Boolean isAllSendChannel;

    /**
     * 支持发放的业务渠道集合 CouponChangeChannelV2
     */
    @JsonProperty("SendChannelList")
    @Schema(description = "支持发放的业务渠道集合 CouponChangeChannelV2")
    private List<Integer> sendChannelList;

    /**
     * 可核销业务渠道集合 CouponChangeChannelV2
     */
    @JsonProperty("UseChannelList")
    @Schema(description = "可核销业务渠道集合 CouponChangeChannelV2")
    private List<Integer> useChannelList;

    //endregion

    //region 创建方节点信息

    /**
     * 创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @JsonProperty("CreateNodeType")
    @Schema(description = "创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）")
    private Integer createNodeType;

    /**
     * 创建方节点ID
     */
    @JsonProperty("CreateNodeID")
    @Schema(description = "创建方节点ID")
    private Long createNodeId;

    /**
     * 创建方节点名
     */
    @JsonProperty("CreateNodeName")
    @Schema(description = "创建方节点名")
    private String createNodeName;

    //endregion

    //region 组织架构节点

    /**
     * 可发放方组织架构节点集合
     */
    @JsonProperty("SendNodeList")
    @Schema(description = "可发放方组织架构节点集合")
    private List<CardVoucherRuleOrgDTO> sendNodeList;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<CardVoucherRuleOrgDTO> useNodeList;

    //endregion
}
