package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 跳转按钮
 */
@Data
public class JumpButton {

    /**
     * 显示按钮（true：显示，false：不显示）
     */
    @JsonProperty("Show")
    @Schema(description = "显示按钮（true：显示，false：不显示）")
    private Boolean show;

    /**
     * 按钮名字
     */
    @JsonProperty("Name")
    @Schema(description = "按钮名字")
    private String name;

    /**
     * 系统资源ID
     */
    @JsonProperty("SysResID")
    @Schema(description = "系统资源ID")
    private Long sysResID;

    /**
     * 跳转url
     */
    @JsonProperty("Url")
    @Schema(description = "跳转url")
    private String url;
}
