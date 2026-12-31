package com.jd.mallcoo.custom.core.client.useridentity.dto;

/**
 * 有效身份查询请求
 * groupId/mallId 二选一；userId/mobile 二选一；identityTypeId/identityTypeCode 可选
 */
public class EffectiveIdentityRequest {

    /** 集团ID；与 mallId 二选一，groupId 优先 */
    private Long groupId;

    /** 商场ID；仅传 mallId 时据此查 groupId */
    private Long mallId;

    /** 用户中心用户ID；与 mobile 二选一 */
    private Long userId;

    /** 手机号；与 userId 二选一 */
    private String mobile;

    /** 身份类型ID；与 identityTypeCode 二选一，均可不传则查全部类型 */
    private Long identityTypeId;

    /** 身份类型编码；与 identityTypeId 二选一 */
    private String identityTypeCode;

    public Long getGroupId() { return groupId; }
    public void setGroupId(Long groupId) { this.groupId = groupId; }
    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }
    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }
    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }
    public Long getIdentityTypeId() { return identityTypeId; }
    public void setIdentityTypeId(Long identityTypeId) { this.identityTypeId = identityTypeId; }
    public String getIdentityTypeCode() { return identityTypeCode; }
    public void setIdentityTypeCode(String identityTypeCode) { this.identityTypeCode = identityTypeCode; }
}
