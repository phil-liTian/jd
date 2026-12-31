package com.jd.mallcoo.custom.contract.dto.comm;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class ModulsByNameRequest extends BaseMallIDRequest {
    private String templateName;
    private String configNo;

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public String getTemplateName() {
        return templateName;
    }

    public void setTemplateName(String templateName) {
        this.templateName = templateName;
    }

    @Override
    public String validate() {
        if (getMallID() == 0) {
            return "商场id错误";
        }
        if (StrUtil.isEmpty(templateName) && StrUtil.isEmpty(configNo)) {
            return "模板名称和模板编号不能同时为空";
        }
        return super.validate();
    }
}
