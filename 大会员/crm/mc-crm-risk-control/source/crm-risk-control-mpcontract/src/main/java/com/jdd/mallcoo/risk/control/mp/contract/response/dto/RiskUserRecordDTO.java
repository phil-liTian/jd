package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import com.jdd.mallcoo.crm.risk.control.enums.SensitiveTypeEnum;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
@ApiModel
public class RiskUserRecordDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 名单类型 0：未设置，1：黑名单，2：白名单
     */
    @ApiModelProperty(value = "名单类型 0：未设置，1：黑名单，2：白名单")
    private Integer blackWhite;

    /**
     * 标记人ID
     */
    @ApiModelProperty(value = "标记人ID")
    private Long markId;

    /**
     * 标记人
     */
    @ApiModelProperty(value = "标记人")
    private String marker;

    /**
     * 标记时间
     */
    @ApiModelProperty(value = "标记时间")
    private LocalDateTime markTime;

    /**
     * 开始时间
     */
    @ApiModelProperty(value = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    /**
     * 黑名单规则Id集合
     */
    @ApiModelProperty(value = "黑名单规则Id集合")
    private List<Long> ruleIds;

    /**
     * 标记状态：1代表生效中，2代表已失效，3代表待生效
     */
    @ApiModelProperty(value = "标记状态：1代表生效中，2代表已失效，3代表待生效")
    private Integer markerStatus;

    public Integer getMarkerStatus() {
        return markerStatus;
    }

    public void setMarkerStatus(Integer markerStatus) {
        this.markerStatus = markerStatus;
    }

    public List<Long> getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(List<Long> ruleIds) {
        this.ruleIds = ruleIds;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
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

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }

    public Long getMarkId() {
        return markId;
    }

    public void setMarkId(Long markId) {
        this.markId = markId;
    }

    public String getMarker() {
        return marker;
    }

    public void setMarker(String marker) {
        this.marker = marker;
    }

    public LocalDateTime getMarkTime() {
        return markTime;
    }

    public void setMarkTime(LocalDateTime markTime) {
        this.markTime = markTime;
    }
}
