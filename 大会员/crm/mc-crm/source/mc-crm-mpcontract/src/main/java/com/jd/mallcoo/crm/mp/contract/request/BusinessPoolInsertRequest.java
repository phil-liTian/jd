package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 业务池新增参数
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@ApiModel(value = "业务池新增参数")
public class BusinessPoolInsertRequest {

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 业务池名称
     */
    @NotBlank
    @Length(max = 25)
    @ApiModelProperty(value = "业务池名称", required = true)
    private String name;

    /**
     * 业务池类型
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "业务池类型，取值：1-会员池,2-积分池,3-会员积分池", required = true, allowableValues = "1,2,3")
    private Integer businessPoolType;

    /**
     * 备注
     */
    @Length(max = 150)
    @ApiModelProperty(value = "备注，不超过150个字符")
    private String remark;

    /**
     * 业务池包含的项目id集合，可以 null 或空集合。
     */
    @ApiModelProperty(value = "业务池包含的项目id集合，可以 null 或空集合")
    private List<Long> projectIds;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }
}
