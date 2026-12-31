package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@ApiModel
public class CategoryInsertRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;

    /**
     * 项目ID
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;
    /**
     * 父业态id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "父业态id", required = true)
    private Integer parentId;
    /**
     * 业态名称
     */
    @NotEmpty
    @Length(max = 20)
    @ApiModelProperty(value = "业态名称", required = true)
    private String name;
    /**
     * 第三方业态ID
     */
    @Length(max = 32)
    @ApiModelProperty(value = "第三方业态ID")
    private String thirdCategoryId;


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

    public Integer getParentId() {
        return parentId;
    }

    public void setParentId(Integer parentId) {
        this.parentId = parentId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThirdCategoryId() {
        return thirdCategoryId;
    }

    public void setThirdCategoryId(String thirdCategoryId) {
        this.thirdCategoryId = thirdCategoryId;
    }
}
