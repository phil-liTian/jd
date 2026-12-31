package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.BizStatusConverter;
import com.jd.mallcoo.crm.mp.export.converters.DataSourceConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.OriginSystemConverter;

import java.time.LocalDateTime;

public class UserInfoExport extends BaseUserExport {
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    @ExcelIgnore
    private Long userId;
    /**
     * 手机
     */
    @ExcelProperty("手机")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 注册时间
     */
    @ExcelProperty(value = "注册时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 状态
     */
    @ExcelProperty(value = "状态", converter = BizStatusConverter.class)
    private Integer bizStatus;
    /**
     * 激活项目
     */
    @ExcelProperty("激活项目")
    private String projectName;
    /**
     * 激活项目ids
     */
    @ExcelIgnore
    private String projectIds;
    /**
     * 来源系统
     */
    @ExcelProperty(value = "来源系统", converter = OriginSystemConverter.class)
    private Integer originSystem;
    /**
     * 来源平台
     */
    @ExcelProperty(value = "来源平台", converter = DataSourceConverter.class)
    private Integer dataSource;
    /**
     * 最后更新时间
     */
    @ExcelProperty(value = "最后更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(String projectIds) {
        this.projectIds = projectIds;
    }

    public Integer getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Integer originSystem) {
        this.originSystem = originSystem;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
