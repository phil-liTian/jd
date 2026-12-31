package com.jd.mallcoo.crm.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
@ApiModel
public class UserBlackWhiteRequest {
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 标记类型，0:未设置，1：黑名单，2：白名单
     */
    @InList(value = {0,1, 2})
    @ApiModelProperty(value = "标记类型，0：未设置，1：黑名单，2：白名单", required = true)
    private Integer blackWhite;

    @ApiModelProperty(value = "手机号码")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }
}
