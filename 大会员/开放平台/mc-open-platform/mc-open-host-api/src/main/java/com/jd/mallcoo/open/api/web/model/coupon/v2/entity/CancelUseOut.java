package com.jd.mallcoo.open.api.web.model.coupon.v2.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 撤销核销实体-[撤销核销接口]【返回结果】
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelUseOut {

    /**
     * 券码
     */
    private String vCode;

    /**
     * 操作是否成功
     */
    private Boolean isSuccess;

    /**
     * 返回结果状态码
     */
    private Integer code;

    /**
     * 操作描述
     */
    private String msg;

    /**
     * 追踪ID【不可重复(当前应用下必须唯一)】(保持请求的的唯一性，防止重复提交)
     */
    private String traceID;
}
