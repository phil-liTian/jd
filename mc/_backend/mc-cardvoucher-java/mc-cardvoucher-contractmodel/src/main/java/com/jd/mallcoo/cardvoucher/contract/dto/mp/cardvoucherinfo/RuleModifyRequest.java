package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalTime;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券模板新增/编辑 实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券模板新增/编辑 实体")
public class RuleModifyRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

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
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private BigDecimal singleCosts;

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
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 有效期类别
     * <p>枚举类型: IndateType</p>
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private Integer indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime fixedDateEnd;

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

    /**
     * 相对有效期周期类别
     * <p>枚举类型: DateCycleType</p>
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private Integer dateCycleType;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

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

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）")
    private List<JoinMall> joinMallList;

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

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

    /**
     * 商场ID【商场券或集团分配至商场券有值】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【商场券或集团分配至商场券有值】")
    private Long mallID;

    /**
     * 商场名【商场券或集团分配至商场券有值】
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名【商场券或集团分配至商场券有值】")
    private String mallName;

    /**
     * 商场Logo【商场券有值】
     */
    @JsonProperty("MallLogo")
    @Schema(description = "商场Logo【商场券有值】")
    private String mallLogo;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private BigDecimal insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
    private Long insteadTime;

    /**
     * 创建人ID
     */
    @JsonProperty("CreateID")
    @Schema(description = "创建人ID")
    private Long createID;

    /**
     * 创建人名称
     */
    @JsonProperty("CreateName")
    @Schema(description = "创建人名称")
    private String createName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @JsonProperty("UpdateID")
    @Schema(description = "最后修改人ID")
    private Long updateID;

    /**
     * 最后修改人名称
     */
    @JsonProperty("UpdateName")
    @Schema(description = "最后修改人名称")
    private String updateName;

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime updateTime;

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
true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差")
    private Boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
true：开启，false：关闭
     */
    @JsonProperty("IsCompenScale")
    @Schema(description = "是否开启按补贴比例配置补差")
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

    /**
     * 核销商户版本ID
     */
    @JsonProperty("VerifiRuleVersionID")
    @Schema(description = "核销商户版本ID")
    private Long verifiRuleVersionID;

    /**
     * 集团ID【集团券有值】
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】")
    private String groupRuleNo;

    /**
     * 券所属层级
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属层级")
    private Integer levelType;

    /**
     * 券层级创建类别
     * <p>枚举类型: CreateLevelType</p>
     */
    @JsonProperty("CreateLevelType")
    @Schema(description = "券层级创建类别")
    private Integer createLevelType;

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

    /**
     * 商户ID【商家券有值】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【商家券有值】")
    private Long shopID;
}
