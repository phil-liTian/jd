package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

public class UserBlackWhiteListRequest {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 标记集合
     */
    private List<UserBlackWhiteRequest> UserBlackWhites;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public List<UserBlackWhiteRequest> getUserBlackWhites() {
        return UserBlackWhites;
    }

    public void setUserBlackWhites(List<UserBlackWhiteRequest> userBlackWhites) {
        UserBlackWhites = userBlackWhites;
    }
}
