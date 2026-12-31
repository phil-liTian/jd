package com.jd.mallcoo.custom.contract.response.hjenergy;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class GetUserEnergyResponse {
    @ApiModelProperty(value = "总条数")
    private long totalCount;

    public long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(long totalCount) {
        this.totalCount = totalCount;
    }

    @ApiModelProperty(value = "累积能量值")
    private long totalEnergyValue;

    @ApiModelProperty(value = "累积支出能量值")
    private long totalDisburseEnergyValue;

    public long getTotalDisburseEnergyValue() {
        return totalDisburseEnergyValue;
    }

    public void setTotalDisburseEnergyValue(long totalDisburseEnergyValue) {
        this.totalDisburseEnergyValue = totalDisburseEnergyValue;
    }

    private List<UserEnergyModel> userEnergyModelList;

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public List<UserEnergyModel> getUserEnergyModelList() {
        return userEnergyModelList;
    }

    public void setUserEnergyModelList(List<UserEnergyModel> userEnergyModelList) {
        this.userEnergyModelList = userEnergyModelList;
    }

    public static class UserEnergyModel{
        @ApiModelProperty(value = "绿能明细ID")
        private long id;

        @ApiModelProperty(value = "绿能明细编号")
        private String energyNo;

        @ApiModelProperty(value = "任务编号")
        private String taskNo;

        @ApiModelProperty(value = "当发生扣减时，以发生动作记录为任务名称 兑换树苗、兑换积分、兑换碳、兑换礼品")
        private String taskName;

        @ApiModelProperty(value = "任务图标")
        private String taskIcon;

        @ApiModelProperty(value = "任务记录时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime taskRecordTime;

        @Field(value = "兑换类型")
        private Integer exchangeType;

        @ApiModelProperty(value = "正值为增加能量；负值为扣减能量")
        private Integer energyValue;

        @ApiModelProperty(value = "记录创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime createTime;

        @ApiModelProperty(value = "更新时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime updateTime;

        /**
         * 能量 收集时间
         */
        @ApiModelProperty(value = "能量 收集时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime collectTime;

        public LocalDateTime getCollectTime() {
            return collectTime;
        }

        public void setCollectTime(LocalDateTime collectTime) {
            this.collectTime = collectTime;
        }

        public LocalDateTime getTaskRecordTime() {
            return taskRecordTime;
        }

        public void setTaskRecordTime(LocalDateTime taskRecordTime) {
            this.taskRecordTime = taskRecordTime;
        }

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public Integer getExchangeType() {
            return exchangeType;
        }

        public void setExchangeType(Integer exchangeType) {
            this.exchangeType = exchangeType;
        }

        public String getEnergyNo() {
            return energyNo;
        }

        public void setEnergyNo(String energyNo) {
            this.energyNo = energyNo;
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

        public LocalDateTime getUpdateTime() {
            return updateTime;
        }

        public void setUpdateTime(LocalDateTime updateTime) {
            this.updateTime = updateTime;
        }

        public String getTaskNo() {
            return taskNo;
        }

        public void setTaskNo(String taskNo) {
            this.taskNo = taskNo;
        }
    }
}

