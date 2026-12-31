package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 检查使用距离输出
 */
@Data
@Accessors(chain = true)
public class CheckUseDist_Out {

    /**
     * 券码（如果传入VCodeList，则建议使用此列比对）
     */
    private String VCode;

    /**
     * 券ID（如果传入CouponIDList，则建议使用此列比对）
     */
    private Long CouponID;

    /**
     * 检查通过（用户距离商场距离在配置的距离内）
     */
    private Boolean CheckOK;
}