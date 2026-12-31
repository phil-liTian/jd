package com.jdd.mallcoo.crm.risk.control.mp.domain;

import java.util.List;

public class UserSimpleListParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 用户ID集合
     */
    private List<Long> userId;


    /**
     * 手机号码集合
     */
    private List<String> mobiles;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public List<Long> getUserId() {
        return userId;
    }

    public void setUserId(List<Long> userId) {
        this.userId = userId;
    }

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
    }
}

