package com.jd.mallcoo.custom.mp.contract.dto.comm;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveTemplateRequest extends IdRequest {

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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
    //    /**
//     * 页面id
//     */
//    private Long pageId;

//    /**
//     * 页面名称
//     */
//    private String pageName;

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

    @Override
    public String validate() {
        if(StrUtil.isEmpty(configNo)){
            return "模板编号不能为空";
        }
        if(StrUtil.isEmpty(name)){
            return "模板名称不能为空";
        }
        if(moduleNum==null||moduleNum==0){
            return "模块数量必须大于0";
        }
        return super.validate();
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
