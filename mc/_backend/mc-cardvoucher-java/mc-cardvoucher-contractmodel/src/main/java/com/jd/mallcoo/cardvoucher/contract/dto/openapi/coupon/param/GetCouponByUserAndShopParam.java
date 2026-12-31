package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.param;

import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParamPage;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 获取当前用户在特点商户下可以核销的券列表接口[参数]
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取当前用户在特点商户下可以核销的券列表接口参数")
public class GetCouponByUserAndShopParam extends BaseParamPage implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     * <p>枚举值: 0-无意义的, 1-代金券, 2-折扣券, 3-兑换券, 4-优惠券, 5-停车券, 6-团购券, 7-入场券</p>
     */
    @Schema(description = "券类型")
    @JsonProperty("Type")
    private Integer type;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 商户ID
     */
    @Schema(description = "商户ID")
    @JsonProperty("ShopID")
    private Long shopID;
}
