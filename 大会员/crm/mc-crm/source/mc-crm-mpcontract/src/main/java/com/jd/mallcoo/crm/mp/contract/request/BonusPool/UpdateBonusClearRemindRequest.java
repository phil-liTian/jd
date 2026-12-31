package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRemindDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRemindItemDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.UpdateBonusClearRemindDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 编辑积分清零消息提醒规则接口入参
 *
 * @author gelian
 * @date 2020/9/4 16:07
 */
@ApiModel(value = "编辑指定消费积分规则接口入参")
public class UpdateBonusClearRemindRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目Id（查询此项目对应的积分池）
     */
    @ApiModelProperty(value = "项目Id（查询此项目对应的积分池）", required = true)
    private Long projectId;

    /**
     * 积分池id（优先根据此值查询）
     */
    @ApiModelProperty(value = "积分池id（优先根据此值查询）", required = true)
    private Long bonusPoolId;

    /**
     * 积分清零提醒
     */
    @NotNull
    @ApiModelProperty(value = "积分清零提醒", required = true)
    private UpdateBonusClearRemindDTO bonusClearRemind;

    /**
     * 积分清零通知
     */
    @NotNull
    @ApiModelProperty(value = "积分清零通知", required = true)
    private UpdateBonusClearRemindDTO bonusClearInform;
/*
    *//**
     * 是否开启消息清零提醒 0:否|1:是
     *//*
    @ApiModelProperty(value = "是否开启消息清零提醒 0:否|1:是", required = true)
    private Integer isOpenRemind;

    *//**
     * 消息清零提醒 时分秒（HH:mm:ss）
     *//*
    @ApiModelProperty(value = "消息清零提醒 时分秒（HH:mm:ss）", required = true)
    private String bonusClearRemindHH;

    *//**
     * 预提醒提前天数
     *//*
    @ApiModelProperty(value = "预提醒提前天数", required = true)
    private Integer bonusClearDay;

    *//**
     * 是否开启消息清零通知 0:否|1:是
     *//*
    @ApiModelProperty(value = "是否开启消息清零通知 0:否|1:是", required = true)
    private Integer isOpenInform;

    *//**
     * 消息清零提醒通知 时分秒（HH:mm:ss）
     *//*
    @ApiModelProperty(value = "消息清零提醒通知 时分秒（HH:mm:ss）", required = true)
    private String bonusClearInformHH;*/

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }


    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public UpdateBonusClearRemindDTO getBonusClearRemind() {
        return this.bonusClearRemind;
    }

    public void setBonusClearRemind(UpdateBonusClearRemindDTO bonusClearRemind) {
        this.bonusClearRemind = bonusClearRemind;
    }

    public UpdateBonusClearRemindDTO getBonusClearInform() {
        return this.bonusClearInform;
    }

    public void setBonusClearInform(UpdateBonusClearRemindDTO bonusClearInform) {
        this.bonusClearInform = bonusClearInform;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
