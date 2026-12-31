package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetRewardListByTypeRequest extends BasePageRequest {

    @ApiModelProperty(value = "奖赏类型")
    private Integer rewardType;

    @ApiModelProperty(value = "奖赏子类型")
    private List<String> rewardDetailTypeName;

    @ApiModelProperty(value = "奖赏类型")
    private Integer rewardUse;

    @ApiModelProperty(value = "所属商场")
    private Integer mainMall;

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public List<String> getRewardDetailTypeName() {
        return rewardDetailTypeName;
    }

    public void setRewardDetailTypeName(List<String> rewardDetailTypeName) {
        this.rewardDetailTypeName = rewardDetailTypeName;
    }

    public Integer getRewardUse() {
        return rewardUse;
    }

    public void setRewardUse(Integer rewardUse) {
        this.rewardUse = rewardUse;
    }

    public Integer getMainMall() {
        return mainMall;
    }

    public void setMainMall(Integer mainMall) {
        this.mainMall = mainMall;
    }
}
