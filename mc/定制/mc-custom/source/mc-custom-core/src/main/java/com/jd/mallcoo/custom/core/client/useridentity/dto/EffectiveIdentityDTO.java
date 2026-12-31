package com.jd.mallcoo.custom.core.client.useridentity.dto;

/**
 * 有效身份DTO
 */
public class EffectiveIdentityDTO {

    /** 记录ID */
    private Long recordId;

    /** 集团ID */
    private Long groupId;

    /** 身份类型ID */
    private Long identityTypeId;

    /** 身份标识 */
    private String identityKey;

    /** 用户手机号 */
    private String userMobile;

    /** 用户中心用户ID */
    private Long userId;

    /** 匹配方式 */
    private Integer userMatchMode;

    /** 匹配值 */
    private String userMatchValue;

    /** 绑定状态：1待绑定 2已绑定 3冲突 */
    private Integer bindingStatus;

    public Long getRecordId() { return recordId; }
    public void setRecordId(Long recordId) { this.recordId = recordId; }
    public Long getGroupId() { return groupId; }
    public void setGroupId(Long groupId) { this.groupId = groupId; }
    public Long getIdentityTypeId() { return identityTypeId; }
    public void setIdentityTypeId(Long identityTypeId) { this.identityTypeId = identityTypeId; }
    public String getIdentityKey() { return identityKey; }
    public void setIdentityKey(String identityKey) { this.identityKey = identityKey; }
    public String getUserMobile() { return userMobile; }
    public void setUserMobile(String userMobile) { this.userMobile = userMobile; }
    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }
    public Integer getUserMatchMode() { return userMatchMode; }
    public void setUserMatchMode(Integer userMatchMode) { this.userMatchMode = userMatchMode; }
    public String getUserMatchValue() { return userMatchValue; }
    public void setUserMatchValue(String userMatchValue) { this.userMatchValue = userMatchValue; }
    public Integer getBindingStatus() { return bindingStatus; }
    public void setBindingStatus(Integer bindingStatus) { this.bindingStatus = bindingStatus; }
}
