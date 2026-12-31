package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面V2配置名称检查请求DTO
 */

@Schema(description = "页面V2配置名称检查请求")
public class PageV2NameCheckRequest {
    
    @Schema(description = "商场ID", required = true)
    private Long mallID;
    
    @Schema(description = "页面ID")
    private Long pageId;
    
    @Schema(description = "配置名称", required = true)
    private String settingName;
    
    @Schema(description = "平台列表")
    private List<Integer> platForms;

    @Schema(description = "页面ID")
    private Long pageID;

    @Schema(description = "配置名称")
    private String name;

    @Schema(description = "平台类型")
    private Integer platForm;

    @Schema(description = "页面类型")
    private Integer pageType;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getPageId() {
        return pageId;
    }

    public void setPageId(Long pageId) {
        this.pageId = pageId;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
    }

    public List<Integer> getPlatForms() {
        return platForms;
    }

    public void setPlatForms(List<Integer> platForms) {
        this.platForms = platForms;
    }

    public Long getPageID() {
        return pageID;
    }

    public void setPageID(Long pageID) {
        this.pageID = pageID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getPlatForm() {
        return platForm;
    }

    public void setPlatForm(Integer platForm) {
        this.platForm = platForm;
    }

    public Integer getPageType() {
        return pageType;
    }

    public void setPageType(Integer pageType) {
        this.pageType = pageType;
    }
}
