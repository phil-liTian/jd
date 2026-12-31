package com.jd.mallcoo.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 路由模板字段配置（嵌入式子文档）
 *
 * @author mallcoo
 */
public class RouteField {
    /** 字段code，引用 ModelEngineField.code */
    @Field("field_code")
    private Integer fieldCode;

    /** 模型版本ID，引用 ModelEngineVersion.id */
    @Field("model_version_id")
    private Long modelVersionId;

    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }
    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }
}
