package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券冻结/解冻接口返回Entity
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class FreezeAndThawOut {

    /**
     * 券名称
     */
    private String name;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 使用状态（单券状态）
     */
    private Integer useState;

    /**
     * 当前券操作结果
     */
    private Integer code;

    /**
     * 当前券操作结果描述
     */
    private String message;
}
