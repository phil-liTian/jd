package com.jd.mallcoo.crm.contract.request;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel
public class ExportTaskSaveRequest {


    /**
     * 集团ID from group id
     */
    @ApiModelProperty("集团ID from group id")
    private Long groupId;

    /**
     * 项目id
     */
    @ApiModelProperty("项目id")
    private Long projectId;

    /**
     * 任务名称
     */
    @ApiModelProperty("任务名称")
    private String taskName;

    /**
     * 任务类型
     */
    @ApiModelProperty("任务类型")
    private Integer taskType;

    /**
     * 查询条件
     */
    @ApiModelProperty("查询条件")
    private String sqlWhere;
    /**
     * 单页数据量
     */
    @ApiModelProperty("单页数据量")
    private Integer pageSize;
    /**
     * 单个文件数据量
     */
    @ApiModelProperty("单个文件数据量")
    private Integer exportCount;
    /**
     * 导出数据来源
     */
    @ApiModelProperty("导出数据来源")
    private String exportDataSource;

    /**
     * 下载内容描述
     */
    @ApiModelProperty("下载内容描述")
    private String downloadDesc;


    /**
     * 创建人ID
     */
    @ApiModelProperty("创建人ID")
    private Long createrId;

    /**
     * 创建人
     */
    @ApiModelProperty("创建人")
    private String creater;


    /**
     * 数据控制
     */
    @ApiModelProperty("数据控制")
    private String dataControl;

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

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getSqlWhere() {
        return sqlWhere;
    }

    public void setSqlWhere(String sqlWhere) {
        this.sqlWhere = sqlWhere;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    public Integer getExportCount() {
        return exportCount;
    }

    public void setExportCount(Integer exportCount) {
        this.exportCount = exportCount;
    }

    public String getExportDataSource() {
        return exportDataSource;
    }

    public void setExportDataSource(String exportDataSource) {
        this.exportDataSource = exportDataSource;
    }

    public String getDownloadDesc() {
        return downloadDesc;
    }

    public void setDownloadDesc(String downloadDesc) {
        this.downloadDesc = downloadDesc;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public String getDataControl() {
        return dataControl;
    }

    public void setDataControl(String dataControl) {
        this.dataControl = dataControl;
    }
}
