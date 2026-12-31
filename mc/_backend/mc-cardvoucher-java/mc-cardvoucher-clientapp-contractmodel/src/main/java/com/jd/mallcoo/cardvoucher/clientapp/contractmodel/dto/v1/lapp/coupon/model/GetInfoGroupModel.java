package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.GetInfoGroupCoupon;
import com.jd.mallcoo.cardvoucher.coupon.model.NodeDto;
import com.jd.mallcoo.cardvoucher.coupon.model.UseButtonDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据发券订单/券码集合，获取对应的券信息整合 回参
 */
@Data
public class GetInfoGroupModel {

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 券基本信息集合
     */
    @JsonProperty("GetInfoGroupCouponList")
    @Schema(description = "券基本信息集合")
    private List<GetInfoGroupCoupon> getInfoGroupCouponList;

    /**
     * 展示类型
     *
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型")
    private Integer showType;

    /**
     * 可使用的券数量
     */
    @JsonProperty("NormalCount")
    @Schema(description = "可使用的券数量")
    private int normalCount;

    /**
     * 总的券数量
     */
    @JsonProperty("SumCount")
    @Schema(description = "总的券数量")
    private int sumCount;

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     */
    @JsonProperty("IsPartTimeUse")
    @Schema(description = "是否为部分时段可用（true：部分时段可用，false：所有时段可用）")
    private Boolean isPartTimeUse;

    /**
     * 券平台类别
     *
     * <p>枚举类型: PlatformType</p>
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（PlatformType枚举）")
    private Integer platformType;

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
     * 抵用金额(元)
     */
    @JsonProperty("InsteadMoney")
    @Schema(description = "抵用金额(元)")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @JsonProperty("InsteadTime")
    @Schema(description = "抵消时常(分钟)")
    private long insteadTime;

    /**
     * 操作提示 / 使用提示说明
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示 / 使用提示说明")
    private String operationTips;

    /**
     * 券使用按钮
     */
    @JsonProperty("UseButton")
    @Schema(description = "券使用按钮")
    private UseButtonDto useButton;

    /**
     * 是否开启使用范围（true：开启，false：不开启）
     */
    @JsonProperty("IsUseDist")
    @Schema(description = "是否开启使用范围（true：开启，false：不开启）")
    private Boolean isUseDist;

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<NodeDto> useNodeList;
}
