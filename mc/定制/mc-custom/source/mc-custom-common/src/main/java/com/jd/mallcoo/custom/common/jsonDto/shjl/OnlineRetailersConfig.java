package com.jd.mallcoo.custom.common.jsonDto.shjl;


import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/24
 * @description：电商
 */
public class OnlineRetailersConfig implements Serializable {

    //@ApiModelProperty(value = "任务名称类型")
    private Integer taskNameType;

//    @ApiModelProperty(value = "任务名称")
    private String taskName;

//    @ApiModelProperty(value = "奖励条件类型")
    private List<Integer> rewardType;

//    @ApiModelProperty(value = "奖励商品")
    private OnlineProductInfo onlineProductInfo;

//    @ApiModelProperty(value = "奖励方式")
    private List<Integer> rewardWay;

//    @ApiModelProperty(value = "奖励方式名称")
    private String rewardWayName;

//    @ApiModelProperty(value = "分成")
    private Double rewardDivide;

//    @ApiModelProperty(value = "任务单价")
    private Long taskPrice;

//    @ApiModelProperty(value = "任务额度")
    private Long taskQuota;

//    @ApiModelProperty(value = "任务总预算类型")
    private List<Integer> taskTotalPriceType;

//    @ApiModelProperty(value = "任务总预算类型名称")
    private String taskTotalPriceTypeName;

//    @ApiModelProperty(value = "任务总预算")
    private Long taskTotalPrice;

    public String getTaskTotalPriceTypeName() {
        return taskTotalPriceTypeName;
    }

    public void setTaskTotalPriceTypeName(String taskTotalPriceTypeName) {
        this.taskTotalPriceTypeName = taskTotalPriceTypeName;
    }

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

    public OnlineProductInfo getOnlineProductInfo() {
        return onlineProductInfo;
    }

    public void setOnlineProductInfo(OnlineProductInfo onlineProductInfo) {
        this.onlineProductInfo = onlineProductInfo;
    }

    public List<Integer> getRewardWay() {
        return rewardWay;
    }

    public void setRewardWay(List<Integer> rewardWay) {
        this.rewardWay = rewardWay;
    }

    public String getRewardWayName() {
        return rewardWayName;
    }

    public void setRewardWayName(String rewardWayName) {
        this.rewardWayName = rewardWayName;
    }

    public Double getRewardDivide() {
        return rewardDivide;
    }

    public void setRewardDivide(Double rewardDivide) {
        this.rewardDivide = rewardDivide;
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

    public List<Integer> getTaskTotalPriceType() {
        return taskTotalPriceType;
    }

    public void setTaskTotalPriceType(List<Integer> taskTotalPriceType) {
        this.taskTotalPriceType = taskTotalPriceType;
    }

    public Long getTaskTotalPrice() {
        return taskTotalPrice;
    }

    public void setTaskTotalPrice(Long taskTotalPrice) {
        this.taskTotalPrice = taskTotalPrice;
    }
}
