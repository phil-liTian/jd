package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 失败的第三方券码
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class FailVCode {

    private VCode vCode;

    /**
     * 错误信息
     */
    private String message;
}
