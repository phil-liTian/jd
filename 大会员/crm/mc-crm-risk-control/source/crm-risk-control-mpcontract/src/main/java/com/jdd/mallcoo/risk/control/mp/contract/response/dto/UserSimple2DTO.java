package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import com.jdd.mallcoo.crm.risk.control.enums.SensitiveTypeEnum;
import com.jdd.mallcoo.risk.control.common.annotations.Desensitized;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@ApiModel
public class UserSimple2DTO {
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long id;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    @Desensitized(SensitiveTypeEnum.CHINESE_NAME)
    private String userName;
    /**
     * 名单类型 0：未设置，1：黑名单，2：白名单
     */
    @ApiModelProperty(value = "名单类型 0：未设置，1：黑名单，2：白名单")
    private Integer blackWhite;
    /**
     * 会员id
     */
    @ApiModelProperty(value = "会员id")
    private Long memberId;

    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;

    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;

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
     * 标记状态：1代表生效中，2代表已失效
     */
    @ApiModelProperty(value = "标记状态：1代表生效中，2代表已失效")
    private Integer markerStatus;

    public Integer getMarkerStatus() {
        return markerStatus;
    }

    public void setMarkerStatus(Integer markerStatus) {
        this.markerStatus = markerStatus;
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

    public List<Long> getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(List<Long> ruleIds) {
        this.ruleIds = ruleIds;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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
}
