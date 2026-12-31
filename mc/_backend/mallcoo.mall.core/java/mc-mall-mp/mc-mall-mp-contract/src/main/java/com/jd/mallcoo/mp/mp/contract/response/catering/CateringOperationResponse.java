package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 餐饮操作响应DTO（通用success/err模式）
 * 用于ChangeStatus, ChangeStatusBatch等接口
 *
 * @author mallcoo
 */
@Data
@Schema(description = "餐饮操作响应")
public class CateringOperationResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public CateringOperationResponse() {
    }

    public CateringOperationResponse(Boolean success) {
        this.success = success;
    }

    public CateringOperationResponse(Boolean success, String err) {
        this.success = success;
        this.err = err;
    }

    public static CateringOperationResponse ok() {
        return new CateringOperationResponse(true, "");
    }

    public static CateringOperationResponse ok(String message) {
        return new CateringOperationResponse(true, message);
    }

    public static CateringOperationResponse fail(String err) {
        return new CateringOperationResponse(false, err);
    }
}
