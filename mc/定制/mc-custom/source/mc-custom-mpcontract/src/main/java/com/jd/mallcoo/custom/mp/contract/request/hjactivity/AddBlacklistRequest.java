package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 添加黑名单请求类
 */
@ApiModel("添加黑名单请求")
public class AddBlacklistRequest extends BaseMallIDRequest {

    @ApiModelProperty("用户手机号")
    private String mobile;

    @ApiModelProperty("违规类型 1-过号违规 2-一般违规 3-严重违规 4-禁止排号")
    private Integer violationType;

    @ApiModelProperty("备注信息")
    private String remarks;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getViolationType() {
        return violationType;
    }

    public void setViolationType(Integer violationType) {
        this.violationType = violationType;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}