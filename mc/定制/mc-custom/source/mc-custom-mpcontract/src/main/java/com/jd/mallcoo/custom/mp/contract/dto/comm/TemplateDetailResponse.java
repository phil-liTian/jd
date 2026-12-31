package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class TemplateDetailResponse extends BaseDto {
    /**
     * 配置名称
     */
    private String name;

    /**
     * 模板图片
     */
    private String templateImg;

    private Boolean defaultTemplateImg;
    private List<SaveTemplateModuleRequest.Module> modules;

    public Boolean getDefaultTemplateImg() {
        return defaultTemplateImg;
    }

    public void setDefaultTemplateImg(Boolean defaultTemplateImg) {
        this.defaultTemplateImg = defaultTemplateImg;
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

    public List<SaveTemplateModuleRequest.Module> getModules() {
        return modules;
    }

    public void setModules(List<SaveTemplateModuleRequest.Module> modules) {
        this.modules = modules;
    }

}
