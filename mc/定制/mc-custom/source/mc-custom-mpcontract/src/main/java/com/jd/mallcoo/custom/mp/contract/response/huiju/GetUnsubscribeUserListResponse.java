package com.jd.mallcoo.custom.mp.contract.response.huiju;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public class GetUnsubscribeUserListResponse {

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * CRM 标签名
     */
    private String groupName;

    /**
     * CRM 标签名
     */
    private String tagName;

    /**
     * 记录创建者id
     */
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    private String creator;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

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

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
