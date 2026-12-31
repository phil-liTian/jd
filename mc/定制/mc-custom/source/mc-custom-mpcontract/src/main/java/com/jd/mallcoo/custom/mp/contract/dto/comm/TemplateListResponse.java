package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.dto.OperateLogExtend;

import java.util.List;

public class TemplateListResponse extends BaseDto {


    private String configNo;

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
     * 3：下线
     */
    private Integer status;

    private TemplateDevConfig devConfig;    /**
     * 页面描述
     */
    private String description;
    private Boolean defaultTemplateImg;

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

    private List<OperateLogExtend<PageTemplateConfigLog>> logs;

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<OperateLogExtend<PageTemplateConfigLog>> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogExtend<PageTemplateConfigLog>> logs) {
        this.logs = logs;
    }

    public TemplateDevConfig getDevConfig() {
        if(devConfig==null){
            return new TemplateDevConfig();
        }
        return devConfig;
    }

    public void setDevConfig(TemplateDevConfig devConfig) {
        this.devConfig = devConfig;
    }
    //    /**
//     * 页面id
//     */
//    private Long pageId;

//    /**
//     * 页面名称
//     */
//    private Long pageName;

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

//    public Long getPageId() {
//        return pageId;
//    }
//
//    public void setPageId(Long pageId) {
//        this.pageId = pageId;
//    }
//
//    public Long getPageName() {
//        return pageName;
//    }
//
//    public void setPageName(Long pageName) {
//        this.pageName = pageName;
//    }
}
