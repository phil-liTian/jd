package com.jd.mallcoo.custom.mp.contract.response.energy;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 绿能预清零数据导出响应
 * 
 * @author JoyCode
 * @date 2024-11-27
 */
@ApiModel("绿能预清零数据导出响应")
public class PreClearEnergyExportResponse {

    @ApiModelProperty("导出数据列表")
    private List<PreClearEnergyExportItem> exportData;

    @ApiModelProperty("总记录数")
    private Long totalCount;

    @ApiModelProperty("清零年度")
    private Integer clearYear;

    @ApiModelProperty("清零周期")
    private String clearCycle;

    @ApiModelProperty("导出时间")
    private String exportTime;

    public List<PreClearEnergyExportItem> getExportData() {
        return exportData;
    }

    public void setExportData(List<PreClearEnergyExportItem> exportData) {
        this.exportData = exportData;
    }

    public Long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Long totalCount) {
        this.totalCount = totalCount;
    }

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public String getClearCycle() {
        return clearCycle;
    }

    public void setClearCycle(String clearCycle) {
        this.clearCycle = clearCycle;
    }

    public String getExportTime() {
        return exportTime;
    }

    public void setExportTime(String exportTime) {
        this.exportTime = exportTime;
    }

    /**
     * 导出数据项
     */
    @ApiModel("预清零导出数据项")
    public static class PreClearEnergyExportItem {

        @ApiModelProperty("用户ID")
        private Long userId;

        @ApiModelProperty("手机号")
        private String mobile;

        @ApiModelProperty("用户昵称")
        private String nickName;

        @ApiModelProperty("预计清零绿能值")
        private Long preClearEnergyValue;

        @ApiModelProperty("总收入绿能")
        private Long totalIncome;

        @ApiModelProperty("总支出绿能")
        private Long totalExpense;

        @ApiModelProperty("剩余绿能")
        private Long remainingEnergy;

        @ApiModelProperty("创建时间")
        private String createTime;

        public Long getUserId() {
            return userId;
        }

        public void setUserId(Long userId) {
            this.userId = userId;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getNickName() {
            return nickName;
        }

        public void setNickName(String nickName) {
            this.nickName = nickName;
        }

        public Long getPreClearEnergyValue() {
            return preClearEnergyValue;
        }

        public void setPreClearEnergyValue(Long preClearEnergyValue) {
            this.preClearEnergyValue = preClearEnergyValue;
        }

        public Long getTotalIncome() {
            return totalIncome;
        }

        public void setTotalIncome(Long totalIncome) {
            this.totalIncome = totalIncome;
        }

        public Long getTotalExpense() {
            return totalExpense;
        }

        public void setTotalExpense(Long totalExpense) {
            this.totalExpense = totalExpense;
        }

        public Long getRemainingEnergy() {
            return remainingEnergy;
        }

        public void setRemainingEnergy(Long remainingEnergy) {
            this.remainingEnergy = remainingEnergy;
        }

        public String getCreateTime() {
            return createTime;
        }

        public void setCreateTime(String createTime) {
            this.createTime = createTime;
        }
    }
}