package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/** mc-model-engine 识别记录主表的只读映射。 */
@Document(collection = "m_recognition_metadata")
public class MRecognitionMetadata extends BaseEntity {

    /** 宿主订单号。 */
    @Field("order_no")
    private String orderNo;

    /** 识别项目 ID。 */
    @Field("mall_id")
    private Long mallId;

    /** 订单来源类型。 */
    @Field("source_type")
    private Integer sourceType;

    /** 原始单据图片地址。 */
    @Field("image_url")
    private String imageUrl;

    /** 整笔识别状态编码。 */
    @Field("status")
    private Integer status;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }
    public Integer getSourceType() { return sourceType; }
    public void setSourceType(Integer sourceType) { this.sourceType = sourceType; }
    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}
