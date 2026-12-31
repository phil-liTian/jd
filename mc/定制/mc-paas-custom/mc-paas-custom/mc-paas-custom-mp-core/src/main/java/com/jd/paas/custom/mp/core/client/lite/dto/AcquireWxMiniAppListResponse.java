package com.jd.paas.custom.mp.core.client.lite.dto;

public class AcquireWxMiniAppListResponse {
    private String Name;
    private String AppID;
    private String Version;
    private Boolean IsCanJump;
    private Long MiniId;
    private Integer LiteAppType;

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getAppID() {
        return AppID;
    }

    public void setAppID(String appID) {
        AppID = appID;
    }

    public String getVersion() {
        return Version;
    }

    public void setVersion(String version) {
        Version = version;
    }

    public Boolean getCanJump() {
        return IsCanJump;
    }

    public void setCanJump(Boolean canJump) {
        IsCanJump = canJump;
    }

    public Long getMiniId() {
        return MiniId;
    }

    public void setMiniId(Long miniId) {
        MiniId = miniId;
    }

    public Integer getLiteAppType() {
        return LiteAppType;
    }

    public void setLiteAppType(Integer liteAppType) {
        LiteAppType = liteAppType;
    }
}
