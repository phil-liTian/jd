package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

@ApiModel(value = "查询用户信息集合")
public class UserSimpleListRequest {

    /**
     * 集团ID
     */
    @NotNull
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 用户ID集合
     */
    @ApiModelProperty(value = "用户ID集合")
    private List<Long> userId;


    /**
     * 手机号码集合
     */
    @ApiModelProperty(value = "手机号码集合")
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
