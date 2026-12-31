package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.BlackWhiteConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.MarkerStatusConverter;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;

public class RiskUserRecordExport {
    /* 主键
     */
    @ExcelProperty("主键")
    private Long id;
    /**
     * 集团ID
     */
    @ExcelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ExcelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 用户ID
     */
    @ExcelProperty(value = "用户ID")
    private Long userId;

    /**
     * 手机号
     */
    @ExcelProperty(value = "手机号")
    //@Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 名单类型 0：未设置，1：黑名单，2：白名单
     */
    @ExcelProperty(value = "名单类型", converter = BlackWhiteConverter.class)
    private Integer blackWhite;

    /**
     * 标记人ID
     */
    @ExcelProperty(value = "标记人ID")
    private Long markId;

    /**
     * 标记人
     */
    @ExcelProperty(value = "标记人")
    private String marker;

    /**
     * 标记时间
     */
    @ExcelProperty(value = "标记时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime markTime;

    /**
     * 开始时间
     */
    @ExcelProperty(value = "生效开始时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @ExcelProperty(value = "生效结束时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime endTime;

    /**
     * 黑名单规则Id集合
     */
    @ExcelProperty(value = "黑名单规则Id集合")
    private String ruleIds;

    /**
     * 标记状态：1代表生效中，2代表已失效，3代表待生效
     */
    @ExcelProperty(value = "标记状态")
    private String markerStatus;

    /**
     * 更新者用户名
     */
    @ExcelProperty(value = "修改人")
    private String updater;
    /**
     * 更新时间
     */
    @ExcelProperty(value = "最后修改时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public String getRuleIds() {

        if (StringUtils.isBlank(this.ruleIds)) {
            return "";
        }
        return ruleIds.replace("[", "").replace("]", "");
    }

    public void setRuleIds(String ruleIds) {
        this.ruleIds = ruleIds;
    }

    public String getMarkerStatus() {
        LocalDateTime now = LocalDateTime.now();
        if (this.startTime != null && this.endTime != null) {
            if (this.startTime.isBefore(now) && this.endTime.isAfter(now)) {
                return "生效中";
            } else if (this.startTime.isAfter(now) && this.endTime.isAfter(now)) {
                return "待生效";
            } else {
                return "已失效";
            }
        } else {
            return "生效中";
        }
        //return markerStatus;
    }

    public void setMarkerStatus(String markerStatus) {
        this.markerStatus = markerStatus;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
