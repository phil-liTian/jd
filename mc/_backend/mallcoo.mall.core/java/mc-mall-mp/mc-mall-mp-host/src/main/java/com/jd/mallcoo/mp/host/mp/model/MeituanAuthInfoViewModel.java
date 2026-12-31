package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 美团授权信息ViewModel
 */
@Data
@Schema(description = "美团授权信息")
public class MeituanAuthInfoViewModel {

    /**
     * 是否已授权
     */
    @JsonProperty("IsAuthorized")
    @Schema(description = "是否已授权")
    private Boolean isAuthorized;

    /**
     * 是否已过期
     */
    @JsonProperty("IsExpired")
    @Schema(description = "是否已过期")
    private Boolean isExpired;

    /**
     * 是否即将过期
     */
    @JsonProperty("IsAboutToExpired")
    @Schema(description = "是否即将过期")
    private Boolean isAboutToExpired;

    /**
     * 美团BID（商户ID）
     */
    @JsonProperty("BID")
    @Schema(description = "美团BID（商户ID）")
    private String bid;

    /**
     * 状态描述
     */
    @JsonProperty("StatusDescription")
    @Schema(description = "状态描述")
    private String statusDescription;

    /**
     * 状态样式
     */
    @JsonProperty("StatusCss")
    @Schema(description = "状态样式")
    private String statusCss;
}
