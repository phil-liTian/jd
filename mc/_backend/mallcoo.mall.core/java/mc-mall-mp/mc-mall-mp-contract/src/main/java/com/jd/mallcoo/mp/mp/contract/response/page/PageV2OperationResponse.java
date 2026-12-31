package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面V2操作响应DTO（删除、复制等）
 */
@Data
@Schema(description = "页面V2操作响应")
public class PageV2OperationResponse {
    
    @Schema(description = "是否成功")
    private Boolean success;
    
    @Schema(description = "错误信息")
    private String err;
    
    @Schema(description = "操作的数据ID")
    private Long dataId;
    
    public static PageV2OperationResponse success(Long dataId) {
        PageV2OperationResponse response = new PageV2OperationResponse();
        response.setSuccess(true);
        response.setDataId(dataId);
        return response;
    }
    
    public static PageV2OperationResponse fail(String err) {
        PageV2OperationResponse response = new PageV2OperationResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
