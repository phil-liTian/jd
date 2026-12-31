package com.jd.mallcoo.custom.mpcore.client.medal.dto;

/**
 * 移除用户指定勋章参数实体
 */
public class DelUserMedalForOpenRequest {
    private Long mallID;
    private Long medalID;
    private String mobile;
    private Long userId;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getMedalID() {
        return medalID;
    }

    public void setMedalID(Long medalID) {
        this.medalID = medalID;
    }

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
}
