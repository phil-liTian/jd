package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检查核销口令响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "检查核销口令响应")
public class CheckVerifyResponse {

    @Schema(description = "是否成功/可用")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public CheckVerifyResponse() {
    }

    public CheckVerifyResponse(Boolean success) {
        this.success = success;
    }

    public CheckVerifyResponse(Boolean success, String err) {
        this.success = success;
        this.err = err;
    }

    public static CheckVerifyResponse ok() {
        return new CheckVerifyResponse(true);
    }

    public static CheckVerifyResponse fail(String err) {
        return new CheckVerifyResponse(false, err);
    }
}
