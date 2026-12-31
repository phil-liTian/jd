package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Map;

/**
 * 券模板信息
 */
@Data
@Schema(description = "券模板信息")
public class CouponCVRModel {

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 内容描述
     */
    @JsonProperty("Desc")
    @Schema(description = "内容描述")
    private String desc;

    /**
     * 使用时段
     */
    @JsonProperty("PartTime")
    @Schema(description = "使用时段")
    private String partTime;

    /**
     * 商家电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "商家电话")
    private String consumerHotline;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 有效期
     */
    @JsonProperty("expDate")
    @Schema(description = "有效期")
    private String expDate;

    /**
     * 适用商户
     */
    @JsonProperty("shoplistdic")
    @Schema(description = "适用商户")
    private Map<String, String> shoplistdic;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券种类
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券种类")
    private Integer type;

    /**
     * 口令验证
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "口令验证")
    private Boolean isPwdForVerify;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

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
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

}
