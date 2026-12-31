package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetAppNotifyListRequest {

    /**
     * 通知业务名称
     */
    @NotBlank(message = "不能为空")
    private String code;

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
