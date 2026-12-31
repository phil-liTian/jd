package com.jd.mallcoo.cardvoucher.dto.v1.querycvr.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.DateCycleType;
import com.jd.mallcoo.cardvoucher.enums.Basic.IndateType;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;

import java.time.LocalTime;
import java.util.Map;

/**
 * 通过商场ID+券模板ID查询券模板接口 实体
 */
@Data
@Schema(description = "通过商场ID+券模板ID查询券模板接口 实体")
public class CVRByMallIDAndIDs {

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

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
     */
    @JsonProperty("Type")
    @Schema(description = "券种类")
    private CardVoucherType type;

    /**
     * 口令验证
     */
    @JsonProperty("IsPwdForVerify")
    @Schema(description = "口令验证")
    private Boolean isPwdForVerify;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private VerificationType verification;

    /**
     * 有效期是否为空[true:没有有效期;false:有有效期]
     * @deprecated 使用IndateType代替（老数据：IndateType.Empty）
     */
    @JsonProperty("IsEmptyValidityDate")
    @Schema(description = "有效期是否为空[true:没有有效期;false:有有效期]。使用IndateType代替（老数据：IndateType.Empty）")
    @Deprecated
    private Boolean isEmptyValidityDate;

    /**
     * 是否固定日期
     * @deprecated 使用IndateType代替（老数据：true为IndateType.Fixed，false为IndateType.RelativeDays）
     */
    @JsonProperty("IsFixedDate")
    @Schema(description = "是否固定日期。使用IndateType代替（老数据：true为IndateType.Fixed，false为IndateType.RelativeDays）")
    @Deprecated
    private Boolean isFixedDate;

    /**
     * 有效期类别
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private IndateType indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    private String fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    private String fixedDateEnd;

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
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private DateCycleType dateCycleType;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    @Schema(description = "是否第三方券")
    private Boolean isThirdVCode;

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
}
