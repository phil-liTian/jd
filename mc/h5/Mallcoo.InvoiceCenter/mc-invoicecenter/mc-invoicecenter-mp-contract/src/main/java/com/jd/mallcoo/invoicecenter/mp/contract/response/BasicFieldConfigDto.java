package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 11:11
 * @desc : 文件描述
 */
public class BasicFieldConfigDto {

    /**
     * 主键
     */
    private Long id;

    /**
     * 字段类型
     */
    private Integer fieldType;

    /**
     * 字段类型
     */
    private String fieldTypeName;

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
    private List<KeyItemModel> defOpts;

    /**
     * 是否支持多选
     */
    private Boolean supportMutiSelect = false;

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
     * 展示排序
     */
    private int sort;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getFieldType() {
        return fieldType;
    }

    public void setFieldType(Integer fieldType) {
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

    public List<KeyItemModel> getDefOpts() {
        return defOpts;
    }

    public void setDefOpts(List<KeyItemModel> defOpts) {
        this.defOpts = defOpts;
    }

    public String getFieldTypeName() {
        return fieldTypeName;
    }

    public void setFieldTypeName(String fieldTypeName) {
        this.fieldTypeName = fieldTypeName;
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

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public Boolean getSupportMutiSelect() {
        return supportMutiSelect;
    }

    public void setSupportMutiSelect(Boolean supportMutiSelect) {
        this.supportMutiSelect = supportMutiSelect;
    }
}
