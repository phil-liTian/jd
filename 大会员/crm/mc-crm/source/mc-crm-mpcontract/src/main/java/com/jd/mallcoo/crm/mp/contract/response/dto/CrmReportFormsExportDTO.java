package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-10
 */
public class CrmReportFormsExportDTO extends DTOBase {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @ApiModelProperty(value = "积分池ID")
    private Long bonusPoolId;

    /**
     * 文件地址
     */
    @ApiModelProperty(value = "文件地址")
    private String filepath;

    /**
     * 生成类型 1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分
     */
    @ApiModelProperty(value = "生成类型 1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分")
    private Integer createrType;

    /**
     * 生成状态 0代表待生成，1代表生成中，2代表已生成，-1代表生成失败
     */
    @ApiModelProperty(value = "生成状态 0代表待生成，1代表生成中，2代表已生成，-1代表生成失败")
    private Integer createrStatus;

    /**
     * 开始时间
     */
    @ApiModelProperty(value = "开始时间")
    private LocalDateTime beginTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getFilepath() {
        return filepath;
    }

    public void setFilepath(String filepath) {
        this.filepath = filepath;
    }

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
    }

    public Integer getCreaterStatus() {
        return createrStatus;
    }

    public void setCreaterStatus(Integer createrStatus) {
        this.createrStatus = createrStatus;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}
