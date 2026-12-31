package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class TuanGoodDetailDto extends TuanGoodsDto {
    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;
    /**
     * 商家电话
     */
    @JsonProperty("ConsumerHotline")
    @Schema(description = "商家电话")
    private String consumerHotline;
    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private int effectiveDays;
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
     * 适用商户
     */
    @JsonProperty("shoplistdic")
    @Schema(description = "适用商户")
    private List<String> shoplistdic;
    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    @Schema(description = "使用须知")
    private String useDesc;
}
