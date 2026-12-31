package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

@ApiModel(value = "返回本财年计算时间接口请求参数")
public class GetFiscalYearTimeRequest {
    /**
     * 当前日期
     */
    @ApiModelProperty(value = "当前日期")
    @NotNull
    private LocalDateTime currentTime;

    /**
     * 会员池ID
     */
    @ApiModelProperty(value = "会员池ID")
    @Min(1)
    private Long memberPoolId;

    public LocalDateTime getCurrentTime() {
        return currentTime;
    }

    public void setCurrentTime(LocalDateTime currentTime) {
        this.currentTime = currentTime;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

}
