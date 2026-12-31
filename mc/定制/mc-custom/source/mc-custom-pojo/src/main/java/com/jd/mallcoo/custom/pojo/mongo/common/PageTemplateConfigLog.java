package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

public class PageTemplateConfigLog extends BaseMallIdEntity {
    public PageTemplateConfigLog(){
        this.pageModules=new ArrayList<>();
    }
    /**
     * 配置名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 模板图片
     */
    @Field(value = "TemplateImg")
    private String templateImg;

    /**
     * 模块数量
     */
    @Field(value = "ModuleNum")
    private Integer moduleNum;

    /**
     * 模板状态
     * 0：初始
     * 1：草稿
     * 2：上线
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 页面描述
     */
    @Field(value = "Description")
    private String description;
    /**
     * 开发配置
     */
    @Field(value = "DevConfig")
    private TemplateDevConfig devConfig;
    @Field(value = "PageModules")
    private List<PageModule> pageModules;

    public TemplateDevConfig getDevConfig() {
        return devConfig;
    }

    public void setDevConfig(TemplateDevConfig devConfig) {
        this.devConfig = devConfig;
    }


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

    public List<PageModule> getPageModules() {
        return pageModules;
    }

    public void setPageModules(List<PageModule> pageModules) {
        this.pageModules = pageModules;
    }
}
