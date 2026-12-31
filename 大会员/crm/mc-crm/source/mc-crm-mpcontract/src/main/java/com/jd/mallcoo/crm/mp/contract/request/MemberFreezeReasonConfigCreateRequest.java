package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@ApiModel
public class MemberFreezeReasonConfigCreateRequest {
    /**
     * 项目Id
     */
    @NotNull
    @ApiModelProperty(value = "项目Id", required = true)
    private Long projectId;

    /**
     * 会员冻结原因主键
     */
    @NotBlank
    @Length(max = 15)
    @ApiModelProperty(value = "会员冻结原因主键，限长15个字符", required = true)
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
