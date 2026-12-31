package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模板参数
 * @author liuxiaoqing45
 * @date 2022-04-19
 */
public class HJServiceRegisterParameter {

    /**
     * 字段类型（1：常量，2：input,3:select）
     */
    @Field("FieldType")
    private  int fieldType;
    /**
     * 前端展示名称
     */
    @Field("FieldDesc")
    private String fieldDesc ;
    /**
     * 占位符
     */
    @Field("PlaceHolder")
    private String placeHolder;
    /**
     * select的选项
     */
    @Field("FieldOptions")
    private List<String>  fieldOptions;

    public List<String> getFieldOptions() {
        return fieldOptions;
    }

    public void setFieldOptions(List<String> fieldOptions) {
        this.fieldOptions = fieldOptions;
    }

    public int getFieldType() {
        return fieldType;
    }

    public void setFieldType(int fieldType) {
        this.fieldType = fieldType;
    }

    public String getFieldDesc() {
        return fieldDesc;
    }

    public void setFieldDesc(String fieldDesc) {
        this.fieldDesc = fieldDesc;
    }

    public String getPlaceHolder() {
        return placeHolder;
    }

    public void setPlaceHolder(String placeHolder) {
        this.placeHolder = placeHolder;
    }
}
