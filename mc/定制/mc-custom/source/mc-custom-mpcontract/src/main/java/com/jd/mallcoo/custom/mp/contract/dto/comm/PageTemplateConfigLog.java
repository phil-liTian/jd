package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class PageTemplateConfigLog extends BaseDto {
    /**
     * 配置名称
     */
    private String name;

    /**
     * 模板图片
     */
    private String templateImg;

    /**
     * 模块数量
     */
    private Integer moduleNum;

    /**
     * 模板状态
     * 0：初始
     * 1：草稿
     * 2：上线
     */
    private Integer status;
    /**
     * 页面描述
     */
    private String description;
    /**
     * 开发配置
     */
    private TemplateDevConfig devConfig;
    private List<SaveTemplateModuleRequest.Module> pageModules;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTemplateImg() {
        return templateImg;
    }

    public void setTemplateImg(String templateImg) {
        this.templateImg = templateImg;
    }

    public Integer getModuleNum() {
        return moduleNum;
    }

    public void setModuleNum(Integer moduleNum) {
        this.moduleNum = moduleNum;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public TemplateDevConfig getDevConfig() {
        return devConfig;
    }

    public void setDevConfig(TemplateDevConfig devConfig) {
        this.devConfig = devConfig;
    }

    public List<SaveTemplateModuleRequest.Module> getPageModules() {
        return pageModules;
    }

    public void setPageModules(List<SaveTemplateModuleRequest.Module> pageModules) {
        this.pageModules = pageModules;
    }
}
