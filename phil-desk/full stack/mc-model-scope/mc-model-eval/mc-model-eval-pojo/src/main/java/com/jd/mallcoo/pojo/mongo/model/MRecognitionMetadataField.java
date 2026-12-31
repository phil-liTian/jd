package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/** mc-model-engine 识别字段记录表的只读映射。 */
@Document(collection = "model_engine_recognition_metadata_field")
public class MRecognitionMetadataField extends BaseEntity {

    /** 关联识别记录主表 ID。 */
    @Field("metadata_id")
    private Long metadataId;

    /** 产出字段的模型版本 ID。 */
    @Field("model_version_id")
    private Long modelVersionId;

    /** 统一字段编码。 */
    @Field("field_code")
    private Integer fieldCode;

    /** 模型原始识别值。 */
    @Field("value")
    private String value;

    /** Engine 数据清洗后的识别值。 */
    @Field("clean_value")
    private String cleanValue;

    /** 识别状态编码。 */
    @Field("status")
    private Integer status;

    public Long getMetadataId() { return metadataId; }
    public void setMetadataId(Long metadataId) { this.metadataId = metadataId; }
    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }
    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }
    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }
    public String getCleanValue() { return cleanValue; }
    public void setCleanValue(String cleanValue) { this.cleanValue = cleanValue; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
