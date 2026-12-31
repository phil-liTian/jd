package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-12
 */
public class CrmReportFormsExportInsert2Request {
    /**
     * 集团id
     */
    @NotNull
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 积分池id
     */
    @NotNull
    @ApiModelProperty(value = "积分池id", required = true)
    private Long bonusPoolId;
    /**
     * 类型，1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分
     */
    @NotNull
    @InList(value = {2, 3})
    @ApiModelProperty(value = "类型，1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分", required = true)
    private Integer createrType;
    /**
     * 结束时间，当 createrType=2 时必传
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

    public Integer getCreaterType() {
        return createrType;
    }

    public void setCreaterType(Integer createrType) {
        this.createrType = createrType;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}
