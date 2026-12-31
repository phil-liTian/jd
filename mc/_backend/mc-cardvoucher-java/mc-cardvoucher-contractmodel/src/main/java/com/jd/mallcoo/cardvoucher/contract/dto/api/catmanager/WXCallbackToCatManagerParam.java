package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 微信收券列表入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "微信收券列表入参")
public class WXCallbackToCatManagerParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 冻结表ID
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表ID")
    private Long id;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 标识
     */
    @JsonProperty("GUID")
    @Schema(description = "标识")
    private String guid;
}
