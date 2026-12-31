package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信素材操作响应DTO
 */
@Data
@Schema(description = "微信素材操作响应")
public class WeixinMaterialOperationResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "数据")
    private WeixinMaterialDto data;
    
    public void setSuccess(Boolean success) {
        this.success = success;
    }
    
    public void setErr(String err) {
        this.err = err;
    }
    
    public void setData(WeixinMaterialDto data) {
        this.data = data;
    }

    public static WeixinMaterialOperationResponse ok() {
        WeixinMaterialOperationResponse response = new WeixinMaterialOperationResponse();
        response.setSuccess(true);
        return response;
    }

    public static WeixinMaterialOperationResponse ok(WeixinMaterialDto data) {
        WeixinMaterialOperationResponse response = new WeixinMaterialOperationResponse();
        response.setSuccess(true);
        response.setData(data);
        return response;
    }

    public static WeixinMaterialOperationResponse fail(String err) {
        WeixinMaterialOperationResponse response = new WeixinMaterialOperationResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
