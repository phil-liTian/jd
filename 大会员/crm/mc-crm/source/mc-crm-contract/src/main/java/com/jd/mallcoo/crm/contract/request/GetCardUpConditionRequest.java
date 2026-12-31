package com.jd.mallcoo.crm.contract.request;

/**
 * 获取升级到目标卡条件
 * @author zzc
 */
public class GetCardUpConditionRequest {
    private long projectId;
    private long userId;
    /**
     * 用户外部编号
     */
    private String userRefId;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }
}
