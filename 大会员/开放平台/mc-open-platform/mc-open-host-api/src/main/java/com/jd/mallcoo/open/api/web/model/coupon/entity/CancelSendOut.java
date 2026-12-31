package com.jd.mallcoo.open.api.web.model.coupon.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 券作废（领取撤销）接口返回的实体
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelSendOut {

    /**
     * 券码（操作成功的有值，不成功的无值）
     */
    private String vCode;

    /**
     * 操作是否成功（true：成功，false：失败）
     */
    private Boolean isSuccess = false;

    /**
     * Code
     */
    private Integer code;

    /**
     * 提示信息
     */
    private String msg;
}
