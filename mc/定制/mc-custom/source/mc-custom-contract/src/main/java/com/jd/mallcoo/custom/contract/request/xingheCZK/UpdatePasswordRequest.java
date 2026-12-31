package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdatePasswordRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "原密码")
    private String oldPwd;

    @ApiModelProperty(value = "新密码")
    private String newPwd;

    @ApiModelProperty(value = "短信验证码")
    private String vCode;

    /**
     * 修改密码类型
     * 1：找回密码
     * 2：短信验证码修改密码
     * 3：原密码修改密码
     */
    @ApiModelProperty(value = "修改密码类型")
    private Integer changeType;

    public String getOldPwd() {
        return oldPwd;
    }

    public void setOldPwd(String oldPwd) {
        this.oldPwd = oldPwd;
    }

    public String getNewPwd() {
        return newPwd;
    }

    public void setNewPwd(String newPwd) {
        this.newPwd = newPwd;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getChangeType() {
        return changeType;
    }

    public void setChangeType(Integer changeType) {
        this.changeType = changeType;
    }
}
