package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetRewardListRequest extends BasePageRequest {

    @ApiModelProperty(value = "奖赏名称")
    private String rewardName;


    @ApiModelProperty(value = "奖赏类型")
    private Integer rewardType;
    /**
     * 状态
     * 选项，具体看下方明细表
     * 100000000	草稿  == MP 后台 异常状态
     * 100000001	启用
     * 100000002	停用
     */
    @ApiModelProperty(value = "状态： * 100000000 草稿  == MP 后台 异常状态 * 100000001 启用  * 100000002 停用")
    private Integer statusCode;

    public String getRewardName() {
        return rewardName;
    }

    public void setRewardName(String rewardName) {
        this.rewardName = rewardName;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Integer getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(Integer statusCode) {
        this.statusCode = statusCode;
    }
}
