package com.jd.paas.custom.mp.contract.response.page;


import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.jd.paas.custom.mp.contract.request.page.SaveTemplateModuleRequest;
import lombok.Data;

import java.util.List;

@Data
public class TemplateDetailResponse extends BaseDTO {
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
}
