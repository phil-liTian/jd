package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 企微客户简单模型
 * 对应 C# CorpCustomerSimpleModel
 */
public class CorpCustomerSimpleModel {
    
    /**
     * 服务商主体下的外部联系人UserID
     */
    @JsonProperty("externalUserId")
    private String externalUserId;
    
    /**
     * 猫酷用户ID
     */
    @JsonProperty("mcUserId")
    private Long mcUserId;
    
    /**
     * 企微客户联系人ID
     */
    @JsonProperty("followUsers")
    private List<CorpFollowUserSimpleModel> followUsers;

    public String getExternalUserId() {
        return externalUserId;
    }

    public void setExternalUserId(String externalUserId) {
        this.externalUserId = externalUserId;
    }

    public Long getMcUserId() {
        return mcUserId;
    }

    public void setMcUserId(Long mcUserId) {
        this.mcUserId = mcUserId;
    }

    public List<CorpFollowUserSimpleModel> getFollowUsers() {
        return followUsers;
    }

    public void setFollowUsers(List<CorpFollowUserSimpleModel> followUsers) {
        this.followUsers = followUsers;
    }
}