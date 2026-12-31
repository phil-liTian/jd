package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 出参
 */
@Data
@Schema(description = "我的券列表查询（支持多种组合条件，查询某个用户的券列表） 出参")
public class GetMyCouponListModel implements Serializable {

    private static final long serialVersionUID = 1L;

    //region 券模板表数据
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
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;
    //endregion

    //region 券表数据
    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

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
     * 券有效期描述【老，为了兼容老版本的小程序】
     */
    @JsonProperty("ValidityPeriodDesc")
    @Schema(description = "券有效期描述【老，为了兼容老版本的小程序】")
    private String validityPeriodDesc;

    /**
     * 券有效期描述【新】
     */
    @JsonProperty("ValidityPeriodDescNew")
    @Schema(description = "券有效期描述【新】")
    private String validityPeriodDescNew;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 卡券展示码（相对地址，需要自己加上 "m-t.mallcoo.cn/a/home/service/"（示例） 拼接后使用）
     */
    @JsonProperty("CodeUrl")
    @Schema(description = "卡券展示码（相对地址，需要自己加上 \"m-t.mallcoo.cn/a/home/service/\"（示例） 拼接后使用）")
    private String codeUrl;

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
     * 券投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "券投放ID")
    private Long picmid;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【一级渠道ID】")
    private String thirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】")
    private String thirdPartyItemID;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【三级渠道ID】")
    private String bussinessID;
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
