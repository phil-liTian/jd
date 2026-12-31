package com.jd.mallcoo.custom.mpcore.client.useridentity.dto;

/**
 * 可用身份类型查询请求（groupId 与 mallId 二选一，groupId 优先）
 */
public class AvailableIdentityTypeRequest {

    /** 集团ID；与 mallId 二选一，groupId 优先 */
    private Long groupId;

    /** 商场ID；仅传 mallId 时据此查 groupId，并按项目可见性过滤 */
    private Long mallId;

    public Long getGroupId() { return groupId; }
    public void setGroupId(Long groupId) { this.groupId = groupId; }
    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }
}
