package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:08
 * @desc : 文件描述
 */
public class BasicDataConfigDto {
    /**
     * 主键
     */
    private Long id;

    /**
     * 基础数据类型
     */
    private Integer dataType;

    /**
     * 基础数据类型名称
     */
    private String dataTypeName;

    /**
     * 数据项值
     */
    private Integer dataValue;

    /**
     * 数据项目名称
     */
    private String dataName;

    /**
     * 是否适用所有商场
     */
    private boolean supportAllMall;

    /**
     * 适用商场
     */
    private List<Long> mallIds;

    /**
     * 适用商场
     */
    private String supportMalls;

    /**
     * 记录创建时间
     */
    private LocalDateTime createTime;

    /**
     * 记录更新者用户名
     */
    private String updator;

    /**
     * 记录更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 关联3rdMallID
     */
    private Long trdMallID;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getDataTypeName() {
        return dataTypeName;
    }

    public void setDataTypeName(String dataTypeName) {
        this.dataTypeName = dataTypeName;
    }

    public Integer getDataValue() {
        return dataValue;
    }

    public void setDataValue(Integer dataValue) {
        this.dataValue = dataValue;
    }

    public String getDataName() {
        return dataName;
    }

    public void setDataName(String dataName) {
        this.dataName = dataName;
    }

    public boolean isSupportAllMall() {
        return supportAllMall;
    }

    public void setSupportAllMall(boolean supportAllMall) {
        this.supportAllMall = supportAllMall;
    }

    public String getSupportMalls() {
        return supportMalls;
    }

    public void setSupportMalls(String supportMalls) {
        this.supportMalls = supportMalls;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getDataType() {
        return dataType;
    }

    public void setDataType(Integer dataType) {
        this.dataType = dataType;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    public Long getTrdMallID() {
        return trdMallID;
    }

    public void setTrdMallID(Long trdMallID) {
        this.trdMallID = trdMallID;
    }
}
