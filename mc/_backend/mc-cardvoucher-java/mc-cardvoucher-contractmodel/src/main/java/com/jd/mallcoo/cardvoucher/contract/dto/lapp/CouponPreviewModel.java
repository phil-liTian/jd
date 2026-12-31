package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalTime;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * "券模板管理"的卡券预览实体
 */
@Data
public class CouponPreviewModel {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("TypeID")
    @Schema(description = "TypeID")
    private Integer typeID;

    @JsonProperty("TypeName")
    @Schema(description = "TypeName")
    private String typeName;

    @JsonProperty("Subtitle")
    @Schema(description = "Subtitle")
    private String subtitle;

    @JsonProperty("Name")
    @Schema(description = "Name")
    private String name;

    @JsonProperty("ValidityPeriod")
    @Schema(description = "ValidityPeriod")
    private String validityPeriod;

    @JsonProperty("OverdueTime")
    @Schema(description = "OverdueTime")
    private String overdueTime;

    @JsonProperty("Desc")
    @Schema(description = "Desc")
    private String desc;

    @JsonProperty("PartTime")
    @Schema(description = "PartTime")
    private String partTime;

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
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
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
     * 适用时段[开始]
     */
    @JsonProperty("TimeBegin")
    @Schema(description = "适用时段[开始]")
    private LocalTime[] timeBegin;

    /**
     * 适用时段[结束]
     */
    @JsonProperty("TimeEnd")
    @Schema(description = "适用时段[结束]")
    private LocalTime[] timeEnd;

    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("Week")
    @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)")
    private Integer[] week;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "部分时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    @JsonProperty("ConsumerHotline")
    @Schema(description = "ConsumerHotline")
    private String consumerHotline;

    @JsonProperty("UseDesc")
    @Schema(description = "UseDesc")
    private String useDesc;

    /**
     * 使用状态（单券状态）1:已使用 2:已过期 3:未使用
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）1:已使用 2:已过期 3:未使用")
    private Integer useState;

    @JsonProperty("IsPwdForVerify")
    @Schema(description = "IsPwdForVerify")
    private Boolean isPwdForVerify;

    @JsonProperty("VCode")
    @Schema(description = "VCode")
    private String vCode;

    /**
     * 保存分割的码
     */
    @JsonProperty("SplitVCode")
    @Schema(description = "保存分割的码")
    private String splitVCode;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 二维码or条形码地址
     */
    @JsonProperty("ImgUrl")
    @Schema(description = "二维码or条形码地址")
    private String imgUrl;

    /**
     * 模板ID
     */
    @JsonProperty("CvrID")
    @Schema(description = "模板ID")
    private Long cvrID;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private String operatorTime;

    /**
     * 商户列表
     */
    @JsonProperty("ShopListDic")
    @Schema(description = "商户列表")
    private String[] shopListDic;

    /**
     * 有效期
     */
    @JsonProperty("ExpDate")
    @Schema(description = "有效期")
    private String expDate;

    /**
     * 券码展示
     */
    @JsonProperty("ShowType")
    @Schema(description = "券码展示")
    private Integer showType;
}
