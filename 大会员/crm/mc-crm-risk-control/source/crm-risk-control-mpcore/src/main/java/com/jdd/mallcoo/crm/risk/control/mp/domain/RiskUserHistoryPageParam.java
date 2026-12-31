package com.jdd.mallcoo.crm.risk.control.mp.domain;

import com.jdd.mallcoo.risk.control.common.PageParam;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
public class RiskUserHistoryPageParam extends PageParam {
    private  Long groupId;
    /**
     * 用户id
     */

    @Min(0)
    private long userId;

    private String mobile;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
