package com.jd.mallcoo.cardvoucher.contract.dto.openapi.putincoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.entity.DailyPartTime;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * [获取券模板与对应投放库存信息接口]返回结果
 */
@Data
public class GetPutInCouponRuleManageModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private String picmid;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverGount")
    @Schema(description = "剩余库存")
    private Integer storeOverGount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 每日最多领取数量剩余（输入数字正整数）
     */
    @JsonProperty("EDMaxGetOverplus")
    @Schema(description = "每日最多领取数量剩余（输入数字正整数）")
    private Integer edMaxGetOverplus;

    /**
     * 卡券模板编号
     */
    @JsonProperty("CouponRuleNo")
    @Schema(description = "卡券模板编号")
    private String couponRuleNo;

    /**
     * 券标题(名称)
     */
    @JsonProperty("CouponName")
    @Schema(description = "券标题(名称)")
    private String couponName;

    /**
     * 券副标题
     */
    @JsonProperty("CouponSubtitle")
    @Schema(description = "券副标题")
    private String couponSubtitle;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("CouponType")
    @Schema(description = "卡券类型")
    private Integer couponType;

    /**
     * 简介
     */
    @JsonProperty("CouponDesc")
    @Schema(description = "简介")
    private String couponDesc;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 是否固定日期
     */
    @JsonProperty("IsFixedDate")
    @Schema(description = "是否固定日期")
    private Boolean isFixedDate;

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
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private Integer effectiveDays;

    /**
     * 可用时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("PartTimeList")
    @Schema(description = "可用时段集合(存储：1 [代表周一]，2 [代表周二]...)")
    private List<Integer> partTimeList;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "是否开启口令验证")
    private Boolean isPwdForVerify;

    /**
     * 展示类型 二维码|1 条形码|2
     * <p>枚举类型: CouponShowType</p>
     */
    @JsonProperty("ShowType")
    @Schema(description = "展示类型 二维码|1 条形码|2")
    private Integer showType;

    /**
     * 每日可用时段
     */
    @JsonProperty("DPTList")
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    /**
     * 操作提示(例如：到店请主动出示券，由店员核销。)
     */
    @JsonProperty("OperationTips")
    @Schema(description = "操作提示(例如：到店请主动出示券，由店员核销。)")
    private String operationTips;

    /**
     * 使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)")
    private String useDesc;
}
