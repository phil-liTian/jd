package com.jd.mallcoo.open.api.web.model.customization.coupon;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 接收武商券核销通知参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ReceiveUseNotifyParam {

    // TODO: 根据实际业务需求添加字段
    @JsonProperty("CouponCode")
    private String couponCode;

    @JsonProperty("ShopCode")
    private String shopCode;

    @JsonProperty("OrderNo")
    private String orderNo;
}
