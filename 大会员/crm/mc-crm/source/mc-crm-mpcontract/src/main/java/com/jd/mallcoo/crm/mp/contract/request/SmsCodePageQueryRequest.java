package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

/**
 * @author yuanchengman
 * @date 2021-05-11
 */
@ApiModel
public class SmsCodePageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id", required = false)
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id", required = false)
    private Long projectId;

    /**
     * 手机号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;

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
}
