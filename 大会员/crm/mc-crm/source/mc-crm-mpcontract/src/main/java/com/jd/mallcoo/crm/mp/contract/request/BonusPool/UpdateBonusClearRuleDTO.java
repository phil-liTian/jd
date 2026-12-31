package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 编辑指定积分清零规则
 * @author gelian
 * @date 2020/9/2 11:54
 */
@ApiModel(value = "编辑指定积分清零规则")
public class UpdateBonusClearRuleDTO {
    /**
     * 主键ID
     */
    @ApiModelProperty(value = "主键ID")
    private Long id;

    /**
     * 清除时间
     */
    @ApiModelProperty(value = "清除时间")
    private LocalDateTime clearTime;

    /**
     * 清除截止年
     */
    @ApiModelProperty(value = "清除截止年")
    private Integer clearYear;

    /**
     * 清除积分截止时间
     */
    @ApiModelProperty(value = "清除积分截止时间")
    private LocalDateTime clearEndTime;

    /**
     * 更改的版本
     */
    @ApiModelProperty(value = "更改的版本")
    private Integer upVersion;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getClearTime() {
        return this.clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public Integer getClearYear() {
        return this.clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public LocalDateTime getClearEndTime() {
        return this.clearEndTime;
    }

    public void setClearEndTime(LocalDateTime clearEndTime) {
        this.clearEndTime = clearEndTime;
    }

    public Integer getUpVersion() {
        return this.upVersion;
    }

    public void setUpVersion(Integer upVersion) {
        this.upVersion = upVersion;
    }
}
