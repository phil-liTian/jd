package com.jdd.mallcoo.crm.risk.control.mp.domain;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import com.jdd.mallcoo.risk.control.common.PageParam;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
public class RiskUserRecordPageParam extends PageParam {
    /**
     * 集团id
     */
    @NotNull
    @Min(0)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(0)
    private Long projectId;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    private String mobile;
    /**
     * 名单类型 0：未设置，1：黑名单，2：白名单
     */
    private Integer blackWhite;
    /**
     * 标记时间
     */
    private LocalDateTime markTimeStart;
    /**
     * 标记时间
     */
    private LocalDateTime markTimeEnd;

    /**
     * 项目id
     */
    private Long userId;

    /**
     * 标记状态：1代表生效中，2代表已失效，3代表待生效
     */
    private Integer markerStatus;

    /**
     * 子规则ID
     */
    private Long ruleId;


    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getMarkerStatus() {
        return markerStatus;
    }

    public void setMarkerStatus(Integer markerStatus) {
        this.markerStatus = markerStatus;
    }

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }

    public LocalDateTime getMarkTimeStart() {
        return markTimeStart;
    }

    public void setMarkTimeStart(LocalDateTime markTimeStart) {
        this.markTimeStart = markTimeStart;
    }

    public LocalDateTime getMarkTimeEnd() {
        return markTimeEnd;
    }

    public void setMarkTimeEnd(LocalDateTime markTimeEnd) {
        this.markTimeEnd = markTimeEnd;
    }
}
