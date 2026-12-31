package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("分页查询参数")
public class BusinessPoolPageQuery2Request extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 用户id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 业务池类型
     */
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "业务池类型，1-会员池，2-积分池，3-会员积分池")
    private Integer businessPoolType;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }
}
