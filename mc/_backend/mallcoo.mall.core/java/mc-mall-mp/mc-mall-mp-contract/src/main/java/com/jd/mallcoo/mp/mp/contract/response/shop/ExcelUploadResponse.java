package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * Excel上传响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "Excel上传响应")
public class ExcelUploadResponse {

    @Schema(description = "是否成功")
    private Boolean isSuccess;

    @Schema(description = "错误信息")
    private String err;

    public ExcelUploadResponse() {
    }

    public ExcelUploadResponse(Boolean isSuccess, String err) {
        this.isSuccess = isSuccess;
        this.err = err;
    }

    public static ExcelUploadResponse ok() {
        return new ExcelUploadResponse(true, "");
    }

    public static ExcelUploadResponse ok(String message) {
        return new ExcelUploadResponse(true, message);
    }

    public static ExcelUploadResponse fail(String err) {
        return new ExcelUploadResponse(false, err);
    }
}
