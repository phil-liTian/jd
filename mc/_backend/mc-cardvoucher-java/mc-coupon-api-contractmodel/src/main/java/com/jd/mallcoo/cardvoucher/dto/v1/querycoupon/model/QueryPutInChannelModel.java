package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 渠道信息
 */
@Data
@Schema(description = "渠道信息")
public class QueryPutInChannelModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 投放渠道ID
     */
    @JsonProperty("ID")
    @Schema(description = "投放渠道ID")
    private Long id;

    /**
     * 渠道编号
     */
    @JsonProperty("ChannelNo")
    @Schema(description = "渠道编号")
    private String channelNo;

    /**
     * 渠道名称
     */
    @JsonProperty("Name")
    @Schema(description = "渠道名称")
    private String name;

    /**
     * 枚举渠道值
     */
    @JsonProperty("ChannelEnumValue")
    @Schema(description = "枚举渠道值")
    private Integer channelEnumValue;
}
