package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面列表视图请求DTO (PageV2版本)
 * 对应PageV2Controller.PageListView方法的参数
 */
@Data
@Schema(description = "页面列表视图请求")
public class PageV2ListViewRequest {
    
    @Schema(description = "商场ID", example = "10001", required = true)
    private Long mallID;
    
    @Schema(description = "应用平台", example = "3")
    private Integer platForm;
    
    @Schema(description = "页面位置", example = "1")
    private Integer pageType;
    
    @Schema(description = "关键字")
    private String key;
    
    @Schema(description = "回调函数名")
    private String jsFunc;
    
    @Schema(description = "第几页", example = "1")
    private Integer pageIndex;
    
    @Schema(description = "每页数据", example = "10")
    private Integer pageSize;
}
