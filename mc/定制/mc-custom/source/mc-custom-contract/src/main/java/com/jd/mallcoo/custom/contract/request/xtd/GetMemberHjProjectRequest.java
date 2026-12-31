package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author liuxiaoqing45
 * @date 2026-03-30
 */
public class GetMemberHjProjectRequest  {

    @Min(0)
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
