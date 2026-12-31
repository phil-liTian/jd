package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/** 模型版本字段配置。 */
public class FieldDTO {

    /** 字段 code（唯一）。 */
    @Field("code")
    private Integer code;

    /** 模型结果中的映射字段名。 */
    @Field("mapping_field")
    private String mappingField;

    /** 对外输出字段名。 */
    @Field("out_field")
    private String outField;

    /** 是否只落库、不返回给调用方。 */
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
