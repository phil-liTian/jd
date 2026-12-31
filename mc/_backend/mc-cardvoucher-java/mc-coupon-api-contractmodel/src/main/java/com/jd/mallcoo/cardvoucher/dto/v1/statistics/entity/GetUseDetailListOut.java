package com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 核销明细列表 分页，按核销时间倒叙排列 实体
 */
@Data
@Schema(description = "核销明细列表 分页，按核销时间倒叙排列 实体")
public class GetUseDetailListOut implements Serializable {

    private static final long serialVersionUID = 1L;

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
     * 券副标题
     */
    @JsonProperty("SubTitle")
    @Schema(description = "券副标题")
    private String subTitle;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 核销时间
     */
    @JsonProperty("VeriTime")
    @Schema(description = "核销时间")
    private LocalDateTime veriTime;

    /**
     * 用户手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "用户手机号")
    private String mobile;

    /**
     * 券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类型")
    private Integer type;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】")
    private String operatorName;
}
