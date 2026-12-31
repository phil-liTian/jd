package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.mp.export.converters.BizStatusConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.time.LocalDateTime;

public class CategoryExport {
    /**
     * 业态id
     */
    @ExcelProperty("业态id")
    private Long id;
    /**
     * 业态名称
     */
    @ExcelProperty("业态名称")
    private String name;
    /**
     * 父业态id
     */
    @ExcelProperty("父业态id")
    private Integer parentId;
    /**
     * 父业态名称
     */
    @ExcelProperty("父业态名称")
    private String parentName;
    /**
     * 集团ID
     */
    @ExcelIgnore
    private Long groupId;

    /**
     * 项目ID
     */
    @ExcelIgnore
    private Long projectId;
    /**
     * 层级
     */
    @ExcelIgnore
    private Integer level;
    /**
     * 第三方业态id
     */
    @ExcelProperty("第三方业态id")
    private String thirdCategoryId;

    /**
     * 创建人
     */
    @ExcelProperty("创建人")
    private String creater;

    /**
     * 创建时间
     */
    @ExcelProperty(value = "创建时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;

    /**
     * 更新人
     */
    @ExcelProperty("更新人")
    private String updater;

    /**
     * 更新时间
     */
    @ExcelProperty(value = "更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @ExcelProperty(value = "状态", converter = BizStatusConverter.class)
    private Integer bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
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

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
