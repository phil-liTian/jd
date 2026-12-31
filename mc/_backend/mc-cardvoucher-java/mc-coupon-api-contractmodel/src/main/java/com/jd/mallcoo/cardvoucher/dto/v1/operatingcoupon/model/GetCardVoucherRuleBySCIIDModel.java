package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 通过发券ID查询券模板信息 返回值
 */
@Data
@Schema(description = "通过发券ID查询券模板信息 返回值")
public class GetCardVoucherRuleBySCIIDModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

    /**
     * 投放券模板ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放券模板ID")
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

    /**
     * 类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    /**
     * 类型简称
     */
    @JsonProperty("TypeName")
    @Schema(description = "类型简称")
    private String typeName;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;

    /**
     * 使用时段
     */
    @JsonProperty("PartTime")
    @Schema(description = "使用时段")
    private String partTime;

    /**
     * 客服电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "客服电话")
    private String consumerHotline;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 有效期描述
     */
    @JsonProperty("ValidityPeriod")
    @Schema(description = "有效期描述")
    private String validityPeriod;
}
