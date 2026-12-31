package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券 使用按钮配置
 */
@Data
public class UseButton {

    /**
     * 券使用按钮动作类型
     */
    @JsonProperty("UseButtonType")
    @Schema(description = "券使用按钮动作类型")
    private Integer useButtonType;

    /**
     * 券使用按钮url地址
     */
    @JsonProperty("UseButtonUrl")
    @Schema(description = "券使用按钮url地址")
    private String useButtonUrl;

    /**
     * 券使用按钮名字
     */
    @JsonProperty("UseButtonName")
    @Schema(description = "券使用按钮名字")
    private String useButtonName;
}
