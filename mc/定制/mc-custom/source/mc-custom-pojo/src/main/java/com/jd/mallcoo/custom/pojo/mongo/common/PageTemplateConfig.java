package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLogExtend;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模板配置
 */
@Document(collection = "PageTemplateConfig")
public class PageTemplateConfig extends BaseMallIdEntity {
    public PageTemplateConfig(){
        this.status=0;
    }

    /**
     * 模板编号
     */
    @Field(value = "ConfigNo")
    private String configNo;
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
     * 是否启用默认模板图
     */
    @Field(value = "DefaultTemplateImg")
    private Boolean defaultTemplateImg;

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

    @Field(value = "Logs")
    private List<OperateLogExtend<PageTemplateConfigLog>> logs;


    /**
     * 开发配置
     */
    @Field(value = "DevConfig")
    private TemplateDevConfig devConfig;

    public Boolean getDefaultTemplateImg() {
        return defaultTemplateImg;
    }

    public void setDefaultTemplateImg(Boolean defaultTemplateImg) {
        this.defaultTemplateImg = defaultTemplateImg;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public TemplateDevConfig getDevConfig() {
        return devConfig;
    }

    public void setDevConfig(TemplateDevConfig devConfig) {
        this.devConfig = devConfig;
    }
    //    /**
//     * 页面id
//     */
//    @Field(value = "PageId")
//    private Long pageId;

//    /**
//     * 页面名称
//     */
//    @Field(value = "PageName")
//    private Long pageName;


    public List<OperateLogExtend<PageTemplateConfigLog>> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogExtend<PageTemplateConfigLog>> logs) {
        this.logs = logs;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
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
        if(status==null){
            status=0;
        }
        return status;
    }

    public void setStatus(Integer status) {
        if(status==null){
            status=0;
        }
        this.status = status;
    }

//    public Long getPageId() {
//        return pageId;
//    }
//
//    public void setPageId(Long pageId) {
//        this.pageId = pageId;
//    }

//    public Long getPageName() {
//        return pageName;
//    }
//
//    public void setPageName(Long pageName) {
//        this.pageName = pageName;
//    }
}
