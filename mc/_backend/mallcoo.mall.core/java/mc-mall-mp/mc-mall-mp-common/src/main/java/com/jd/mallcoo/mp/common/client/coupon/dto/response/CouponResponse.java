package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 优惠券返回响应
 * 对应 C#: APIResponse<T>
 */
@Data
public class CouponResponse<T> {

    /**
     * 返回状态码
     */
    @JsonProperty("Code")
    private Integer code;

    /**
     * 返回数据
     */
    @JsonProperty("Data")
    private T data;

    /**
     * 返回状态描述
     */
    @JsonProperty("Message")
    private String message;

    /**
     * 构造函数
     */
    public CouponResponse() {
        this.code = 1; // Success
        this.message = "success";
    }

    /**
     * 判断是否成功
     */
    public boolean isSuccess() {
        return code != null && code == 1;
    }
}