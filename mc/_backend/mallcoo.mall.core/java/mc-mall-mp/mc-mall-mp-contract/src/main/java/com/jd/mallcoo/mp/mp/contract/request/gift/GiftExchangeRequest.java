package com.jd.mallcoo.mp.mp.contract.request.gift;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 礼品兑换请求
 */
@Data
@Schema(description = "礼品兑换请求")
public class GiftExchangeRequest {

    /**
     * 礼品ID
     */
    @Schema(description = "礼品ID")
    private Long giftID;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 兑换数量
     */
    @Schema(description = "兑换数量", example = "1")
    private Integer quantity = 1;

    /**
     * 收货地址ID
     */
    @Schema(description = "收货地址ID")
    private Long addressID;

    /**
     * 备注
     */
    @Schema(description = "备注")
    private String remark;
}
