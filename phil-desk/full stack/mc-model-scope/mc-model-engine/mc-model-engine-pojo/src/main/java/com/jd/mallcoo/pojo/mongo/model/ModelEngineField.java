package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 模型引擎字段实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_field")
public class ModelEngineField extends BaseEntity {
    /** 字段code（唯一） */
    @Field("code")
    private Integer code;

    /** 字段名称 */
    @Field("name")
    private String name;

    /** 数据类型 */
    @Field("data_type")
    private String dataType;

    /** 映射字段名 */
    @Field("mapping_field")
    private String mappingField;

    /** 输出字段名 */
    @Field("out_field")
    private String outField;

    /** 描述 */
    @Field("description")
    private String description;

    /** 是否只保存不输出：true=落库但不返回给调用方，null/false=正常输出 */
    @Field("save_only")
    private Boolean saveOnly;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDataType() {
        return dataType;
    }

    public void setDataType(String dataType) {
        this.dataType = dataType;
    }

    public String getOutField() {
        return outField;
    }

    public void setOutField(String outField) {
        this.outField = outField;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getMappingField() {
        return mappingField;
    }

    public void setMappingField(String mappingField) {
        this.mappingField = mappingField;
    }

    public Boolean getSaveOnly() {
        return saveOnly;
    }

    public void setSaveOnly(Boolean saveOnly) {
        this.saveOnly = saveOnly;
    }
}
