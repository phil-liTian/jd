package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 导出券码绑定用户 返回结果
 */
@Data
@Schema(description = "导出券码绑定用户 返回结果")
public class BindUserByVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 发券方节点ID
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "发券方节点ID")
    private Long sendNodeID;
}
