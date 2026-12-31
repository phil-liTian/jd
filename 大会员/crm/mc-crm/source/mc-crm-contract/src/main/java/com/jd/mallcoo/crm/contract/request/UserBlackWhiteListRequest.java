package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

public class UserBlackWhiteListRequest {

    /**
     * 集团ID
     */
    @NotNull
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 标记集合
     */
    @ApiModelProperty(value = "标记集合", required = true)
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
