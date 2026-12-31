package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.coupon.model.NodeDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取投放的券规则基本信息列表 出参
 */
@Data
public class GetRuleByPutIDsModel {


    @JsonProperty("RuleNo")
    @Schema(description = "券中心的卡券模板编号")
    private String ruleNo;

    /**
     * 券规则ID
     */
    @JsonProperty("CouponRuleID")
    @Schema(description = "券规则ID")
    private Long couponRuleID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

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

    @JsonProperty("SingleCosts")
    @Schema(description = "单张成本[元]")
    private double singleCosts;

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
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriod")
    @Schema(description = "券有效期描述")
    private String validityPeriod;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<NodeDto> useNodeList;

//    /**
//     * 集团ID【集团券有值】
//     */
//    @JsonProperty("GroupID")
//    @Schema(description = "集团ID【集团券有值】")
//    private Long groupID;
//
//    /**
//     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
//     */
//    @JsonProperty("GroupRuleID")
//    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】")
//    private Long groupRuleID;

//    /**
//     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
//     */
//    @JsonProperty("GroupRuleNo")
//    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】")
//    private String groupRuleNo;

//    /**
//     * 商户ID【商家券有值】
//     */
//    @JsonProperty("ShopID")
//    @Schema(description = "商户ID【商家券有值】")
//    private Long shopID;
//
//    /**
//     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
//     */
//    @JsonProperty("ShopRuleID")
//    @Schema(description = "商户券模板ID【仅商户赠与商场的券模板此列有值】")
//    private Long shopRuleID;
//
//    /**
//     * 商户券模板编号【仅商户赠与商场的券模板此列有值】
//     */
//    @JsonProperty("ShopRuleNo")
//    @Schema(description = "商户券模板编号【仅商户赠与商场的券模板此列有值】")
//    private String shopRuleNo;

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
     * 券模板有效期描述
     */
    @JsonProperty("ValidityDateDesc")
    @Schema(description = "券模板有效期描述")
    private String validityDateDesc;

    /**
     * 有效期类别
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private Integer indateType;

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

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private Double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
    private Long insteadTime;

    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    @Schema(description = "单张补贴")
    private Double subsidy;

    /**
     * 是否支持优惠金额补差 true：支持，否则不支持
     */
    @JsonProperty("IsCompensation")
    @Schema(description = "是否支持优惠金额补差 true：支持，否则不支持")
    private Boolean isCompensation;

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
     */
    @JsonProperty("ApplyChannelList")
    @Schema(description = "支持核销的业务渠道集合")
    private List<Integer> applyChannelList;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别")
    private Integer platformType;

    @JsonProperty("ReduceMoney")
    @Schema(description = "减免金额【代金券专用】")
    private Double reduceMoney;

    @JsonProperty("Deductible")
    @Schema(description = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】")
    private Double deductible;

    @JsonProperty("DiscountAmount")
    @Schema(description = "折扣额度【折扣券专用】")
    private Double discountAmount;


    @Schema(description = "是否第三方券")
    @JsonProperty("IsThirdVCode")
    private boolean isThirdVCode;

    @Schema(description = "客服电话")
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    @Schema(description = "简介")
    @JsonProperty("Desc")
    private String desc;

    @Schema(description = "延后生效天数")
    @JsonProperty("DelayEffectiveDays")
    private int delayEffectiveDays;

    @Schema(description = "延后生效天数的时分秒")
    @JsonProperty("DelayEffectiveTime")
    private String delayEffectiveTime;

    @Schema(description = "有效天数")
    @JsonProperty("EffectiveDays")
    private int effectiveDays;

    @Schema(description = "有效天数的时分秒")
    @JsonProperty("EffectiveTime")
    private String effectiveTime;

    @Schema(description = "相对有效期周期类别（DateCycleType 枚举类型）")
    @JsonProperty("DateCycleType")
    private int dateCycleType;

    @Schema(description = "使用须知")
    @JsonProperty("UseDesc")
    private String useDesc;

    @Schema(description = "兑换说明")
    @JsonProperty("exchangeInfo")
    private String ExchangeInfo;

    @Schema(description = "优惠说明")
    @JsonProperty("YouHuiInfo")
    private String youHuiInfo;

    public Boolean getIsCompensation() {
        return isCompensation;
    }

    public void setIsCompensation(Boolean compensation) {
        isCompensation = compensation;
    }

    public Boolean getIsAllApplyBusiness() {
        return isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(Boolean allApplyBusiness) {
        isAllApplyBusiness = allApplyBusiness;
    }

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }
}
