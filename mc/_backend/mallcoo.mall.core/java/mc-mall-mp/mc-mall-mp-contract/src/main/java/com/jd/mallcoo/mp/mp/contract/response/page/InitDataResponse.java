package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 数据初始化响应DTO
 * 对应 initPageRowOldData, initRowNewData, initPageFPhotoOldData, initSpecRowData, initPageJsonOldData 返回
 */
@Data
@Schema(description = "数据初始化响应")
public class InitDataResponse {
    
    @Schema(description = "是否成功")
    private Boolean isSuccess;
    
    @Schema(description = "错误消息")
    private String errMsg;
    
    @Schema(description = "操作日志列表")
    private List<String> data;
}
