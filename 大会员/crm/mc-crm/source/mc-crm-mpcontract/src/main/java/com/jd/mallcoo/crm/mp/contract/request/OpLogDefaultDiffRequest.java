package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-04-09
 */
@ApiModel
public class OpLogDefaultDiffRequest {
    /**
     * 操作日志id
     */
    @NotBlank
    @Length(max = 200)
    @ApiModelProperty(value = "操作日志id", required = true)
    private String id;

    /**
     * 集团Id（集团层查询时传此参数）
     */
    @ApiModelProperty(value = "集团Id")
    private Long groupId;

    /**
     * 项目Id（项目层查询时传此参数）
     */
    @ApiModelProperty(value = "项目Id")
    private Long projectId;

    /**
     * 表名
     */
    @NotBlank
    @Length(max = 200)
    @ApiModelProperty(value = "表名", required = true)
    private String tableName;

    /**
     * 实体id
     */
    @NotBlank
    @Length(max = 200)
    @ApiModelProperty(value = "实体id", required = true)
    private String bizRefId;

    /**
     * 操作时间
     */
    @NotNull
    @ApiModelProperty(value = "操作时间", required = true)
    private LocalDateTime operateTime;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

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

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public String getBizRefId() {
        return bizRefId;
    }

    public void setBizRefId(String bizRefId) {
        this.bizRefId = bizRefId;
    }

    public LocalDateTime getOperateTime() {
        return operateTime;
    }

    public void setOperateTime(LocalDateTime operateTime) {
        this.operateTime = operateTime;
    }
}
