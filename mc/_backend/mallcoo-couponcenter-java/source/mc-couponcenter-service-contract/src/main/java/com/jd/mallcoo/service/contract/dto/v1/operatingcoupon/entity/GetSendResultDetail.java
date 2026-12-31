package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author gelian
 * @date 2025/2/11
 */
@ApiModel("查询异步发券结果单张券明细接口入参")
public class GetSendResultDetail {

    @ApiModelProperty(value = "用户ID", required = true)
    private long UserID;

    @ApiModelProperty(value = "券追踪ID", required = true)
    private String TraceID;

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String traceID) {
        TraceID = traceID;
    }
}
