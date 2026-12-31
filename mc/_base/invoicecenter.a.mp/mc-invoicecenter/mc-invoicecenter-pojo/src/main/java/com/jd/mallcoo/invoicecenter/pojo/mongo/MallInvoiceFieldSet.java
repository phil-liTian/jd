package com.jd.mallcoo.invoicecenter.pojo.mongo;

import com.jd.mallcoo.invoicecenter.common.enums.FieldTypeEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.KeyItem;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.RealPropertyRentInfo;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.TaxCompany;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.HashMap;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 11:00
 * @desc : 项目开票字段配置
 */
@Document(collection = "MallInvoiceFieldSet")
public class MallInvoiceFieldSet extends BaseEntity {

    /**
     * 项目ID
     */
    @Field("MallID")
    private long mallId;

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
     * 是否必填
     */
    private boolean isRequired = false;

    /**
     * 默认值(文本)
     */
    private String defVal = "";

    /**
     * 默认值(选项)
     */
    private List<KeyItem> defOpts;

    /**
     * 展示排序
     */
    private int sort;

    /**
     * 是否有依赖字段
     */
    private boolean hasRelatedField = false;

    /**
     * 依赖字段
     */
    private KeyItem relatedField;

    /**
     * 是否必填
     */
    @Field("must")
    private boolean isMust = false;

    /**
     * 是否有注释说明
     */
    private boolean hasNote = false;

    /**
     * 注释说明
     */
    private  String note;

    /**
     * 是否支持多选
     */
    private Boolean supportMutiSelect = false;

    public Boolean getSupportMutiSelect() {
        return supportMutiSelect;
    }

    public void setSupportMutiSelect(Boolean supportMutiSelect) {
        this.supportMutiSelect = supportMutiSelect;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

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

    public boolean isRequired() {
        return isRequired;
    }

    public void setRequired(boolean required) {
        isRequired = required;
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

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public KeyItem getRelatedField() {
        return relatedField;
    }

    public void setRelatedField(KeyItem relatedField) {
        this.relatedField = relatedField;
    }

    public boolean isHasRelatedField() {
        return hasRelatedField;
    }

    public void setHasRelatedField(boolean hasRelatedField) {
        this.hasRelatedField = hasRelatedField;
    }

    public boolean isMust() {
        return isMust;
    }

    public void setMust(boolean must) {
        isMust = must;
    }

    public boolean isHasNote() {
        return hasNote;
    }

    public void setHasNote(boolean hasNote) {
        this.hasNote = hasNote;
    }

    public String getNote() {
        return note;
    }

    public void setNote(String note) {
        this.note = note;
    }
}
