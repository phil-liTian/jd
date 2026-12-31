package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 识别记录主表
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_recognition_metadata")
public class MRecognitionMetadata extends BaseEntity {

    /** 宿主订单号 */
    @Field("order_no")
    private String orderNo;

    /** 识别商场ID */
    @Field("mall_id")
    private Long mallId;

    /** 订单来源类型：1-photobonus 2-评估 */
    @Field("source_type")
    private Integer sourceType;

    /** 原始小票图地址 */
    @Field("image_url")
    private String imageUrl;

    /** 方案ID快照 */
    @Field("plan_id")
    private Long planId;

    /** 方案版本快照 */
    @Field("plan_version")
    private String planVersion;

    /** 能力域快照列表（一订单一主表，聚合该订单调用的全部能力域快照） */
    @Field("capability_snapshots")
    private List<CapabilitySnapshot> capabilitySnapshots;

    /** 整笔识别状态（RecognitionStatusEnum 码：1=SUCCESS/2=PARTIAL/3=FAILED） */
    @Field("status")
    private Integer status;

    /** 失败错误码（FAILED 时填代表性 errorCode） */
    @Field("error_code")
    private String errorCode;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Integer getSourceType() {
        return sourceType;
    }

    public void setSourceType(Integer sourceType) {
        this.sourceType = sourceType;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public List<CapabilitySnapshot> getCapabilitySnapshots() {
        return capabilitySnapshots;
    }

    public void setCapabilitySnapshots(List<CapabilitySnapshot> capabilitySnapshots) {
        this.capabilitySnapshots = capabilitySnapshots;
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