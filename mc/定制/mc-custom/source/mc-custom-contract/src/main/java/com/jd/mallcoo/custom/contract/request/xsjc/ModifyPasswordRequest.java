package com.jd.mallcoo.custom.contract.request.xsjc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-05-12
 */
public class ModifyPasswordRequest extends BaseMallIDRequest {

    /**
     * 新密码
     */
    @ApiModelProperty(value = "新密码",name="NewPassword")
    @JsonProperty("NewPassword")
    private String newPassword;

    /**
     * 旧密码
     */
    @ApiModelProperty(value = "旧密码",name="OldPassword")
    private  String oldPassword;

    public String getNewPassword() {
        return newPassword;
    }

    public void setNewPassword(String newPassword) {
        this.newPassword = newPassword;
    }

    public String getOldPassword() {
        return oldPassword;
    }

    public void setOldPassword(String oldPassword) {
        this.oldPassword = oldPassword;
    }
}
