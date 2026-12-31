package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/9/15 10:46
 * @desc : 同步吾悦用户信息
 */
public class SyncWyUserRequest extends BaseUserIdRequest {
    /**
     * unionid
     */
    @ApiModelProperty(value = "Unionid")
    private String unionid;

    /**
     * 小程序 openid
     */
    @ApiModelProperty(value = "WxMiniOpenID")
    private String wxMiniOpenID;

    public String getUnionid() {
        return unionid;
    }

    public void setUnionid(String unionid) {
        this.unionid = unionid;
    }

    public String getWxMiniOpenID() {
        return wxMiniOpenID;
    }

    public void setWxMiniOpenID(String wxMiniOpenID) {
        this.wxMiniOpenID = wxMiniOpenID;
    }
}
