package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面操作响应DTO
 * 对应删除、复制等操作返回
 */
@Data
@Schema(description = "页面操作响应")
public class PageOperationResponse {
    
    @Schema(description = "是否成功", example = "true")
    private Boolean success;
    
    @Schema(description = "错误信息")
    private String err;
    
    @Schema(description = "操作类型")
    private String operationType;
    
    @Schema(description = "受影响的数据ID")
    private Long affectedId;
    
    @Schema(description = "额外的返回数据")
    private Object extraData;
    
    public static PageOperationResponse success(Long affectedId) {
        PageOperationResponse response = new PageOperationResponse();
        response.setSuccess(true);
        response.setAffectedId(affectedId);
        return response;
    }
    
    public static PageOperationResponse fail(String err) {
        PageOperationResponse response = new PageOperationResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
