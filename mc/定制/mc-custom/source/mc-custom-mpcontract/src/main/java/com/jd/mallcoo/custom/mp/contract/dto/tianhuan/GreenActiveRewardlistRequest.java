package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class GreenActiveRewardlistRequest extends BasePageRequestV2 {
    private Long activeId;
    private Integer taskType;
    private Integer rewardType;
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    @Override
    public String validate() {
        if(activeId==null||activeId==0){
            return "活动id不能为空";
        }
        return super.validate();
    }
}
