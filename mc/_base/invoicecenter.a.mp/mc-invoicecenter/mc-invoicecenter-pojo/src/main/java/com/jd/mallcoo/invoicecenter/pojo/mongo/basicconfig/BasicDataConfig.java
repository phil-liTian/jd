package com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig;

import com.jd.mallcoo.invoicecenter.common.enums.DataTypeEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.MallItem;
import org.springframework.data.mongodb.core.mapping.Document;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 16:55
 * @desc : 基础数据配置(研发负责)
 */
@Document(collection = "BasicDataConfig")
public class BasicDataConfig extends BaseEntity {
    /**
     * 基础数据类型
     */
    private DataTypeEnum dataType;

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
     * 是否适用所有项目
     */
    private boolean supportAllMall;

    /**
     * 适用项目
     */
    private List<MallItem> supportMalls;

    /**
     * 关联3rdMallID
     */
    private Long trdMallID;

    public DataTypeEnum getDataType() {
        return dataType;
    }

    public void setDataType(DataTypeEnum dataType) {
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

    public boolean isSupportAllMall() {
        return supportAllMall;
    }

    public void setSupportAllMall(boolean supportAllMall) {
        this.supportAllMall = supportAllMall;
    }

    public List<MallItem> getSupportMalls() {
        return supportMalls;
    }

    public void setSupportMalls(List<MallItem> supportMalls) {
        this.supportMalls = supportMalls;
    }

    public Long getTrdMallID() {
        return trdMallID;
    }

    public void setTrdMallID(Long trdMallID) {
        this.trdMallID = trdMallID;
    }
}
