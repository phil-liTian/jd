package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 变更会员等级参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@ApiModel("变更会员等级参数")
public class MemberCardLevelChangeRequest {
    /**
     * 会员id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员id", required = true)
    private Long id;
    /**
     * 会员卡等级id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员卡等级id", required = true)
    private Long memberCardConfigId;
    /**
     * 备注
     */
    @ApiModelProperty(value = "备注", required = true)
    private String remark;

    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
