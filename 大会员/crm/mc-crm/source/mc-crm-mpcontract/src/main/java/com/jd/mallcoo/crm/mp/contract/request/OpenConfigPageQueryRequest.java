package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 分页查询开放平台配置参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@ApiModel("分页查询开放平台配置参数")
public class OpenConfigPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 状态
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "状态，取值：1-正常,2-冻结", allowableValues = "1,2")
    private Integer bizStatus;
    /**
     * 开放平台类型 0:未设置|1:mallcoo
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "开放平台类型 0:未设置|1:mallcoo", allowableValues = "0,1")
    private Integer platformType;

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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }
}
