package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 荟聚导出记录
 */
@Document(collection = "HJExportRecord")
public class ExportRecord extends BaseMallIdEntity {
    /**
     * 荟聚服务 类型枚举
     */
    @Field(value = "ServiceType")
    private Integer serviceType;
    /**
     * 荟聚服务 类型枚举
     */
    @Field(value = "ExportSearchData")
    private String exportSearchData;

    /**
     * 导出字段
     */
    @Field(value ="ExportField")
    private List<String> exportField;

    public List<String> getExportField() {
        return exportField;
    }

    public void setExportField(List<String> exportField) {
        this.exportField = exportField;
    }

    public Integer getServiceType() {
        return serviceType;
    }

    public void setServiceType(Integer serviceType) {
        this.serviceType = serviceType;
    }

    public String getExportSearchData() {
        return exportSearchData;
    }

    public void setExportSearchData(String exportSearchData) {
        this.exportSearchData = exportSearchData;
    }
}
