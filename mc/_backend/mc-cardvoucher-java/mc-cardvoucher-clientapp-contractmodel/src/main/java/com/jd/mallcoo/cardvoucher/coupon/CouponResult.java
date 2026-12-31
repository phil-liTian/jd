package com.jd.mallcoo.cardvoucher.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券中心接口返回结果（泛型）
 *
 * @param <T> 数据类型
 */
@Data
public class CouponResult<T>  {
    /**
     * 返回代码
     */
    @Schema(description = "返回代码")
    private int code;

    /**
     * 返回描述
     */
    @Schema(description = "返回描述")
    private String message;

    /**
     * 返回数据
     */
    @Schema(description = "返回数据")
    private T data;

}
