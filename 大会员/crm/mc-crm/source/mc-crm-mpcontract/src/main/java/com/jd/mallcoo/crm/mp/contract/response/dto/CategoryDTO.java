package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@ApiModel
public class CategoryDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 父业态Code
     */
    @ApiModelProperty(value = "父业态Code")
    private Integer parentId;

    /**
     * 编号
     */
    @ApiModelProperty(value = "编号")
    private Integer code;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String name;

    /**
     * 层级
     */
    @ApiModelProperty(value = "层级")
    private Integer level;

    /**
     * 外部系统业态ID
     */
    @ApiModelProperty(value = "外部系统业态ID")
    private String thirdCategoryId;

    /**
     * 外部系统业态父级ID
     */
    @ApiModelProperty(value = "外部系统业态父级ID")
    private String parentThirdCategoryId;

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

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public String getThirdCategoryId() {
        return thirdCategoryId;
    }

    public void setThirdCategoryId(String thirdCategoryId) {
        this.thirdCategoryId = thirdCategoryId;
    }

    public String getParentThirdCategoryId() {
        return parentThirdCategoryId;
    }

    public void setParentThirdCategoryId(String parentThirdCategoryId) {
        this.parentThirdCategoryId = parentThirdCategoryId;
    }
}
