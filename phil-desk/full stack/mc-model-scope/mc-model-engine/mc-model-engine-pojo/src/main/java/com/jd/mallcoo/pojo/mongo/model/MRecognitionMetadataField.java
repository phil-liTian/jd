package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 识别记录字段表
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_recognition_metadata_field")
public class MRecognitionMetadataField extends BaseEntity {

    /** 关联主表ID */
    @Field("metadata_id")
    private Long metadataId;

    /** 宿主订单号（冗余） */
    @Field("order_no")
    private String orderNo;

    /** 方案ID快照 */
    @Field("plan_id")
    private Long planId;

    /** 路由ID（只存 id，不存版本号） */
    @Field("route_id")
    private Long routeId;

    /** 字段级版本落点ID */
    @Field("model_version_id")
    private Long modelVersionId;

    /** 字段code（ModelFieldEnum.code） */
    @Field("field_code")
    private Integer fieldCode;

    /** 识别值（核查字段存原始分数） */
    @Field("value")
    private String value;

    /** 清洗后的值（数据清洗转换后值，value 保留模型原始输出原样落库） */
    @Field("clean_value")
    private String cleanValue;

    /** 字段识别状态（RecognitionStatusEnum 码：1=SUCCESS/3=FAILED） */
    @Field("status")
    private Integer status;

    /** 失败错误码（status=FAILED 时填，对应 CodeEnum code） */
    @Field("error_code")
    private String errorCode;

    public Long getMetadataId() {
        return metadataId;
    }

    public void setMetadataId(Long metadataId) {
        this.metadataId = metadataId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public Long getRouteId() {
        return routeId;
    }

    public void setRouteId(Long routeId) {
        this.routeId = routeId;
    }

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public Integer getFieldCode() {
        return fieldCode;
    }

    public void setFieldCode(Integer fieldCode) {
        this.fieldCode = fieldCode;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getCleanValue() {
        return cleanValue;
    }

    public void setCleanValue(String cleanValue) {
        this.cleanValue = cleanValue;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }
}
