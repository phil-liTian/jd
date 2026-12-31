package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.enums.BonusClearYearEnum;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.Date;


/**
 * 积分清零规则包装类
 * @author gelian
 * @date 2020/9/2 10:26
 */
public class BonusClearRuleWrapper {
    /**
     * 主键ID
     */
    private Long id;

    /**
     * 清除时间
     */
    private LocalDateTime clearTime;

    /**
     * 清除截止年
     */
    private Integer clearYear;

    /**
     * 清除积分截止时间
     */
    private LocalDateTime clearEndTime;

    /**
     * 更改的版本
     */
    private Integer upVersion;

    public Integer getUpVersion() {
        return upVersion;
    }

    public void setUpVersion(Integer upVersion) {
        this.upVersion = upVersion;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getClearYear() {
        return clearYear;
    }

    public void setClearYear(Integer clearYear) {
        this.clearYear = clearYear;
    }

    public LocalDateTime getClearTime() {
        return this.clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public LocalDateTime getClearEndTime() {
        return this.clearEndTime;
    }

    public void setClearEndTime(LocalDateTime clearEndTime) {
        this.clearEndTime = clearEndTime;
    }
}
