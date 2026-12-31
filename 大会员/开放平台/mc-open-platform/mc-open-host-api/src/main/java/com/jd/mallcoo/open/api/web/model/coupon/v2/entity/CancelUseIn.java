package com.jd.mallcoo.open.api.web.model.coupon.v2.entity;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 撤销核销实体-[撤销核销接口]【入参】
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelUseIn {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 追踪ID【不可重复(当前应用下必须唯一)】(保持请求的的唯一性，防止重复提交)
     */
    @JsonProperty("TraceID")
    private String traceID;
}
