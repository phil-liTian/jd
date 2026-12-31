package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:08
 * @desc : 文件描述
 */
public class BasicDataConfigSimpleDto {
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
     * 关联3rdMallID
     */
    private Long trdMallID;

    public Integer getDataType() {
        return dataType;
    }

    public void setDataType(Integer dataType) {
        this.dataType = dataType;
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

    public Long getTrdMallID() {
        return trdMallID;
    }

    public void setTrdMallID(Long trdMallID) {
        this.trdMallID = trdMallID;
    }
}
