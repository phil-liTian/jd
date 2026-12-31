package com.jd.mallcoo.invitelease.api.core.client.enterprise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 企微关注用户简单模型
 * 对应 C# CorpFollowUserSimpleModel
 */
public class CorpFollowUserSimpleModel {
    
    /**
     * 企微客户联系人ID
     */
    @JsonProperty("userId")
    private String userId;
    
    /**
     * 客户标签ID
     */
    @JsonProperty("tagIds")
    private List<String> tagIds;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public List<String> getTagIds() {
        return tagIds;
    }

    public void setTagIds(List<String> tagIds) {
        this.tagIds = tagIds;
    }
}