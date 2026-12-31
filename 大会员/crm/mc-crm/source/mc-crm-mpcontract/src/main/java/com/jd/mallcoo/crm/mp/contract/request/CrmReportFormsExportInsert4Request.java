package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

public class CrmReportFormsExportInsert4Request {

    /**
     * 集团id
     */
    @NotNull
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 会员池（0为默认值）
     */
    @ApiModelProperty(value = "项目id", required = true)
    private  Long memberPoolId;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }


    /**
     * 结束时间
     */
    @ApiModelProperty(value = "结束时间")
    private LocalDateTime endTime;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }



    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}
