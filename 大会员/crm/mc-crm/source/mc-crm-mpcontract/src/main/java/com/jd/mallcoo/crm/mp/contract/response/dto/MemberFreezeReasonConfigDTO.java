package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@ApiModel
public class MemberFreezeReasonConfigDTO extends DTOBase {
    /**
     * 项目Id
     */
    @ApiModelProperty("项目Id")
    private Long projectId;

    /**
     * 会员冻结原因
     */
    @ApiModelProperty("会员冻结原因")
    private String reason;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }
}
