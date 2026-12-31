package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class IsCompanyInsideAndConfigRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "公司id")
    @JsonProperty("CompanyId")
    private String companyId;

    public String getCompanyId() {
        return companyId;
    }

    public void setCompanyId(String companyId) {
        this.companyId = companyId;
    }



    @Override
    public String validate() {
        if (getMallID() <= 0) {
            return "商场id错误";
        }
        // if (StrUtil.isEmpty(companyId)) {
        //     return "公司id不能为空";
        // }
        if(getUserId()<=0){
            return "用户id必须大于0";
        }
        return super.validate();
    }

}
