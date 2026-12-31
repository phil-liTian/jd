package com.jd.mallcoo.custom.contract.dto.wushang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;

public class GetMemberByMobileOpenRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    private String mobile;

    public String getMobile() {
        return this.mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    @Override
    public String validate() {
        if(StrUtil.isBlank(mobile)){
            return "手机号码不能为空";
        }
        return super.validate();
    }
    

}
