package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.converter.BizStatusEnumValueConverter;
import com.jd.mallcoo.crm.common.converter.EnumValueConvert;

/**
 * 用户状态变更 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class UserStateChangeApiEvent extends BaseApiMsg {
    /**
     * 用户id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户状态
     */
    @JsonProperty("Status")
    @EnumValueConvert(BizStatusEnumValueConverter.class)
    private Integer bizStatus;


    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
