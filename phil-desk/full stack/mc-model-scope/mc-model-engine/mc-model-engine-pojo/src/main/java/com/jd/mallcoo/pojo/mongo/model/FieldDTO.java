package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 *
 * @author zhangzhiyang
 * @date 07 8月 2026
 */
public class FieldDTO {

    /** 字段code（唯一） */
    @Field("code")
    private Integer code;

    /** 映射字段名 */
    @Field("mapping_field")
    private String mappingField;

    /** 输出字段名 */
    @Field("out_field")
    private String outField;

    /** 是否只保存不输出：true=落库但不返回给调用方，null/false=正常输出 */
    @Field("save_only")
    private Boolean saveOnly;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMappingField() {
        return mappingField;
    }

    public void setMappingField(String mappingField) {
        this.mappingField = mappingField;
    }

    public String getOutField() {
        return outField;
    }

    public void setOutField(String outField) {
        this.outField = outField;
    }

    public Boolean getSaveOnly() {
        return saveOnly;
    }

    public void setSaveOnly(Boolean saveOnly) {
        this.saveOnly = saveOnly;
    }
}
