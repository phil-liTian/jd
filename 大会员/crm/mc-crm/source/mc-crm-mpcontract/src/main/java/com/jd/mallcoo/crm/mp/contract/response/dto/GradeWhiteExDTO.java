package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
public class GradeWhiteExDTO extends GradeWhiteDTO {
    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 开卡项目Id
     */
    @ApiModelProperty(value = "开卡项目Id")
    private Long projectId;

    /**
     * 开卡项目名称
     */
    @ApiModelProperty(value = "开卡项目名称")
    private String projectName;

    /**
     * 当前卡级Id
     */
    @ApiModelProperty(value = "当前卡级Id")
    private Long cardTypeId;

    /**
     * 当前卡级名称
     */
    @ApiModelProperty(value = "当前卡级名称")
    private String cardTypeTitle;

    /**
     * 保级进度
     */
    @ApiModelProperty(value = "保级进度")
    private String progress;

    /**
     * 计算执行时间
     */
    @ApiModelProperty(value = "计算执行时间")
    private LocalDateTime runTime;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public String getProgress() {
        return progress;
    }

    public void setProgress(String progress) {
        this.progress = progress;
    }

    public LocalDateTime getRunTime() {
        return runTime;
    }

    public void setRunTime(LocalDateTime runTime) {
        this.runTime = runTime;
    }
}
