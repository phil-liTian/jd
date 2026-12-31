package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 获取当前用户在特定商户下可以核销的券列表接口 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取当前用户在特定商户下可以核销的券列表接口入参")
public class GetCouponByUserAndShopParam extends com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 用户ID【必填】
     */
    @Schema(description = "用户ID【必填】")
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 商户ID【必填】
     */
    @Schema(description = "商户ID【必填】")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 核销方【必填】
     *
     * <p>枚举类型: VerificationType</p>
     */
    @Schema(description = "核销方【必填】")
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 分页大小【选填，默认20】
     */
    @Schema(description = "分页大小【选填，默认20】")
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 页码【选填，默认1】
     */
    @Schema(description = "页码【选填，默认1】")
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    public GetCouponByUserAndShopParam() {
        this.pageSize = 20;
        this.pageIndex = 1;
    }
}
