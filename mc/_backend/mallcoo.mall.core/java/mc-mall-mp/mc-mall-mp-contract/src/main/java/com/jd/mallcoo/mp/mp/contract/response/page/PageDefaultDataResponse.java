package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 页面默认数据响应DTO
 * 对应 getPageDataDefault, getPageDraftData 返回
 */
@Data
@Schema(description = "页面默认数据响应")
public class PageDefaultDataResponse {
    
    @Schema(description = "页面数据JSON")
    private String pageData;
    
    @Schema(description = "页面组件列表")
    private String pageItemList;
    
    @Schema(description = "资源列表")
    private String resListData;
    
    @Schema(description = "行资源列表")
    private String rowResListData;
    
    @Schema(description = "底部资源列表")
    private String bottomResListData;
    
    @Schema(description = "HTML列表")
    private List<String> htmlList;
    
    @Schema(description = "用户信息资源列表")
    private String userInfoResListData;
    
    @Schema(description = "配置名称")
    private String settingName;
    
    @Schema(description = "配置类型")
    private Integer settingType;
    
    @Schema(description = "更新时间")
    private String updateTime;
    
    @Schema(description = "是否可编辑")
    private Boolean isEditable;
}
