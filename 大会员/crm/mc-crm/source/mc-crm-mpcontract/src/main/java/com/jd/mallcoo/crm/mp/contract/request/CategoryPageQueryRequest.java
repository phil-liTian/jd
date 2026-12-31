package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-27
 */
@ApiModel
public class CategoryPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 业态级别
     */
    @InList(value = {1, 2})
    @ApiModelProperty(value = "业态级别，1-一级，2-二级")
    private Integer level;
    /**
     * 状态
     */
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "状态，1-启用，2-禁用，3-已删除")
    private Integer bizStatus;
    /**
     * 业态名称
     */
    @Length(max = 8)
    @ApiModelProperty(value = "业态名称，不超过20个字符")
    private String name;
    /**
     * 父业态code
     */
    @Range(max = Integer.MAX_VALUE)
    @ApiModelProperty(value = "父业态code")
    private Integer parentId;
    /**
     * 起始创建时间
     */
    @ApiModelProperty(value = "起始创建时间")
    private LocalDateTime createTimeStart;
    /**
     * 截止创建时间
     */
    @ApiModelProperty(value = "截止创建时间")
    private LocalDateTime createTimeEnd;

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

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getParentId() {
        return parentId;
    }

    public void setParentId(Integer parentId) {
        this.parentId = parentId;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
