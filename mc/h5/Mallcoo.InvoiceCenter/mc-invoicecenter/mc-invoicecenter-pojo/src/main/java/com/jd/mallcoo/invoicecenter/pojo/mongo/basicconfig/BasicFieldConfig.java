package com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig;

import com.jd.mallcoo.invoicecenter.common.enums.DataTypeEnum;
import com.jd.mallcoo.invoicecenter.common.enums.FieldTypeEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.KeyItem;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.MallItem;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.HashMap;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/03/14 16:55
 * @desc : 基础字段配置(研发负责)
 */
@Document(collection = "BasicFieldConfig")
public class BasicFieldConfig extends BaseEntity {

    /**
     * 字段类型
     */
    private FieldTypeEnum fieldType;

    /**
     * 字段名称
     */
    private String fieldName;

    /**
     * 字段编码
     */
    private String fieldCode;

    /**
     * 字段提示
     */
    private String placeHolder;

    /**
     * 默认值(文本)
     */
    private String defVal = "";

    /**
     * 默认值(选项)
     */
    private List<KeyItem> defOpts;

    /**
     * 是否支持多选
     */
    private Boolean supportMutiSelect = false;

    /**
     * 获取字段类型
     * @return 字段类型枚举
     */
    public FieldTypeEnum getFieldType() {
        return fieldType;
    }

    public void setFieldType(FieldTypeEnum fieldType) {
        this.fieldType = fieldType;
    }

    public String getFieldName() {
        return fieldName;
    }

    public void setFieldName(String fieldName) {
        this.fieldName = fieldName;
    }

    public String getFieldCode() {
        return fieldCode;
    }

    public void setFieldCode(String fieldCode) {
        this.fieldCode = fieldCode;
    }

    public String getPlaceHolder() {
        return placeHolder;
    }

    public void setPlaceHolder(String placeHolder) {
        this.placeHolder = placeHolder;
    }

    public String getDefVal() {
        return defVal;
    }

    public void setDefVal(String defVal) {
        this.defVal = defVal;
    }


    public List<KeyItem> getDefOpts() {
        return defOpts;
    }

    public void setDefOpts(List<KeyItem> defOpts) {
        this.defOpts = defOpts;
    }

    public Boolean getSupportMutiSelect() {
        return supportMutiSelect;
    }

    public void setSupportMutiSelect(Boolean supportMutiSelect) {
        this.supportMutiSelect = supportMutiSelect;
    }
}
