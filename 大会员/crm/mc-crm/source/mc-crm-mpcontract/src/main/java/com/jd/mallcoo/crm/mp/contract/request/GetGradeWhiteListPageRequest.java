package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@ApiModel
public class GetGradeWhiteListPageRequest extends PageBaseRequest {
    /**
     * 会员池Id
     */
    @NotNull
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 关键字（会员卡号、手机号）
     */
    @ApiModelProperty(value = "关键字（会员卡号、手机号）")
    private String keyword;

    /**
     * 开卡项目Id
     */
    @ApiModelProperty(value = "开卡项目Id")
    private Long projectId;

    /**
     * 开卡项目Id
     */
    @ApiModelProperty(value = "导出项目")
    private Long exportProjectId;

    /**
     * 标记开始时间
     */
    @ApiModelProperty(value = "标记开始时间")
    private LocalDateTime updateTimeStart;

    /**
     * 标记截止时间
     */
    @ApiModelProperty(value = "标记截止时间")
    private LocalDateTime updateTimeEnd;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public LocalDateTime getUpdateTimeStart() {
        return updateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        this.updateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return updateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        this.updateTimeEnd = updateTimeEnd;
    }

    public Long getExportProjectId() {
        return exportProjectId;
    }

    public void setExportProjectId(Long exportProjectId) {
        this.exportProjectId = exportProjectId;
    }
}
