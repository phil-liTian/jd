package com.jd.mallcoo.mp.mp.contract.pqr;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 请求模型
 */
@Data
@Schema(description = "请求模型")
public class RequestModel {

    /**
     * 请求头
     */
    @Schema(description = "请求头")
    private Object header;

    public RequestModel() {
        this.header = new Object();
    }
}
