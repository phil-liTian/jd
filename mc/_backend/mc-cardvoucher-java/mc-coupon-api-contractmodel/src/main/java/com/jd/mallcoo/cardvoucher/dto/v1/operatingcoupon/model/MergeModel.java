package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券合并返回Model
 */
@Data
public class MergeModel {

    /**
     * 合并的券数量
     */
    @JsonProperty("Count")
    @Schema(description = "合并的券数量")
    private Integer count;

    /**
     * 新用户关联ID【微信OpenID、支付宝OpenID、……】
     */
    @JsonProperty("NewUserRefID")
    @Schema(description = "新用户关联ID【微信OpenID、支付宝OpenID、……】")
    private String newUserRefID;
}
