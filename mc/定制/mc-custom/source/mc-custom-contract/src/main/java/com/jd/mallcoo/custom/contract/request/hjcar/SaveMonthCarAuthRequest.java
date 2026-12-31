package com.jd.mallcoo.custom.contract.request.hjcar;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 月租车购买协议授权保存请求
 * 记录用户授权信息及授权时间
 */
public class SaveMonthCarAuthRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "用户昵称")
    private String nickName;

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    @Override
    public String validate() {
        return null;
    }
}