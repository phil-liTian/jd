package com.jd.mallcoo.custom.common.jsonDto.shjl;


import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/24
 * @description：注册开卡、积分兑换
 */
public class RegCardOrBonusPointsConfig implements Serializable {

//    @ApiModelProperty(value = "任务名称类型")
    private Integer taskNameType;

//    @ApiModelProperty(value = "任务名称")
    private String taskName;

//    @ApiModelProperty(value = "奖励条件类型")
    private List<Integer> rewardType;

//    @ApiModelProperty(value = "任务单价")
    private Long taskPrice;

//    @ApiModelProperty(value = "任务额度")
    private Long taskQuota;

//    @ApiModelProperty(value = "任务总预算")
    private Long taskTotalPrice;

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public List<Integer> getRewardType() {
        return rewardType;
    }

    public void setRewardType(List<Integer> rewardType) {
        this.rewardType = rewardType;
    }

    public Long getTaskPrice() {
        return taskPrice;
    }

    public void setTaskPrice(Long taskPrice) {
        this.taskPrice = taskPrice;
    }

    public Long getTaskQuota() {
        return taskQuota;
    }

    public void setTaskQuota(Long taskQuota) {
        this.taskQuota = taskQuota;
    }

    public Long getTaskTotalPrice() {
        return taskTotalPrice;
    }

    public void setTaskTotalPrice(Long taskTotalPrice) {
        this.taskTotalPrice = taskTotalPrice;
    }
}
