package com.jd.mallcoo.mp.user.contract.auth;

import javax.validation.constraints.Min;

/**
 * @author xingyuyang
 * @date 2023-05-23
 */
public class GetLoginLogByMIdRequest {

    /**
     * 商场ID
     */
    @Min(1L)
    private Long mallId;

    private Integer userType;
    private Integer logType;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public Integer getLogType() {
        return logType;
    }

    public void setLogType(Integer logType) {
        this.logType = logType;
    }

    public GetLoginLogByMIdRequest() {
        userType = 2;
        logType = 1;
    }
}
