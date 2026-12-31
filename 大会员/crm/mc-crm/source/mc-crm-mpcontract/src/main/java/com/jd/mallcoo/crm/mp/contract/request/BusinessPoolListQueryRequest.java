package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 业务池列表查询参数类
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
@ApiModel(value = "业务池列表查询参数类")
public class BusinessPoolListQueryRequest extends PageBaseRequest {

    /**
     * 集团id
     */
    @Min(1)
    @ApiModelProperty(value = "集团id")
    private Long groupId;

    /**
     * 查询关键字，可查询业务池id、业务池名称
     */
    @Length(max = 20)
    @ApiModelProperty(value = "查询关键字，可查询业务池id、业务池名称，不超过20个字符")
    private String keyword;

    /**
     * 业务池类型
     */
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "业务池类型，取值：1-会员池,2-积分池,3-会员积分池", allowableValues = "1,2,3")
    private Integer businessPoolType;

    /**
     * 业务池包含的项目id
     */
    @Min(1)
    @ApiModelProperty(value = "业务池包含的项目id")
    private Long projectId;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
