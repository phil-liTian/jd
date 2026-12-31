package com.jdd.mallcoo.crm.risk.control.mp.domain;

import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.UserBlackWhiteRequest;

import java.util.List;

public class UserBlackWhiteListParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 标记集合
     */
    private List<UserBlackWhiteParam> UserBlackWhites;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public List<UserBlackWhiteParam> getUserBlackWhites() {
        return UserBlackWhites;
    }

    public void setUserBlackWhites(List<UserBlackWhiteParam> userBlackWhites) {
        UserBlackWhites = userBlackWhites;
    }
}
