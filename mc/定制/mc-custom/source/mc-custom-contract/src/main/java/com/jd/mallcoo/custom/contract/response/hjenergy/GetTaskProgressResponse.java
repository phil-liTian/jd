package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.enums.hj.TaskAuditStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskRewardResultEnum;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class GetTaskProgressResponse {

    @ApiModelProperty(value = "减碳量")
    private double totalCarbonValue;

    @ApiModelProperty(value = "次数")
    private long totalCount;

    @Field(value = "当前任务所获能量值")
    private long totalEnergyValue;

    @ApiModelProperty(value = "记录列表")
    private List<TaskProgressModel> progressList;

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public double getTotalCarbonValue() {
        return totalCarbonValue;
    }

    public void setTotalCarbonValue(double totalCarbonValue) {
        this.totalCarbonValue = totalCarbonValue;
    }

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }

    public List<TaskProgressModel> getProgressList() {
        return progressList;
    }

    public void setProgressList(List<TaskProgressModel> progressList) {
        this.progressList = progressList;
    }

    public static class TaskProgressModel{

        @ApiModelProperty(value = "兑换编号")
        private String exchangeNo;

        @ApiModelProperty(value = "当发生扣减时，以发生动作记录为任务名称 兑换树苗、兑换积分、兑换碳、兑换礼品")
        private String taskName;

        @ApiModelProperty(value = "任务图标")
        private String taskIcon;

        /**
         * 达成值 补充描述
         * 拍照上传/自带杯：【图片地址】
         */
        @Field(value = "上传图片地址")
        private String achievementValueDes;

        @ApiModelProperty(value = "正值为增加能量；负值为扣减能量")
        private Integer energyValue;

//        @Field(value = "碳值")
//        private Integer carbonValue;

        @ApiModelProperty(value = "记录创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "审核状态")
        private Integer auditStatus;
        @ApiModelProperty(value = "审核状态")
        private String auditStatusDes;

        @ApiModelProperty(value = "原因")
        private String reason;

        @ApiModelProperty(value = "发放结果")
        private Integer rewardResult;
        @ApiModelProperty(value = "发放结果")
        private String rewardResultDes;

        public Integer getRewardResult() {
            return rewardResult;
        }

        public void setRewardResult(Integer rewardResult) {
            this.rewardResult = rewardResult;
            if(rewardResult != null){
                this.rewardResultDes = TaskRewardResultEnum.getDesc(rewardResult);
            }
        }

        public String getReason() {
            return reason;
        }

        public void setReason(String reason) {
            this.reason = reason;
        }

        public String getRewardResultDes() {
            return rewardResultDes;
        }

        public void setRewardResultDes(String rewardResultDes) {
            this.rewardResultDes = rewardResultDes;
        }

        public String getAchievementValueDes() {
            return achievementValueDes;
        }

        public void setAchievementValueDes(String achievementValueDes) {
            this.achievementValueDes = achievementValueDes;
        }

        public Integer getAuditStatus() {
            return auditStatus;
        }

        public void setAuditStatus(Integer auditStatus) {
            this.auditStatus = auditStatus;
            if(auditStatus != null){
                this.auditStatusDes = TaskAuditStatusEnum.getDesc(auditStatus);
            }
        }

        public String getTaskName() {
            return taskName;
        }

        public void setTaskName(String taskName) {
            this.taskName = taskName;
        }

        public String getTaskIcon() {
            return taskIcon;
        }

        public void setTaskIcon(String taskIcon) {
            this.taskIcon = taskIcon;
        }

        public Integer getEnergyValue() {
            return energyValue;
        }

        public void setEnergyValue(Integer energyValue) {
            this.energyValue = energyValue;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }

        public String getExchangeNo() {
            return exchangeNo;
        }

        public void setExchangeNo(String exchangeNo) {
            this.exchangeNo = exchangeNo;
        }

//        public Integer getCarbonValue() {
//            return carbonValue;
//        }
//
//        public void setCarbonValue(Integer carbonValue) {
//            this.carbonValue = carbonValue;
//        }

        public String getAuditStatusDes() {
            return auditStatusDes;
        }

        public void setAuditStatusDes(String auditStatusDes) {
            this.auditStatusDes = auditStatusDes;
        }
    }

}
