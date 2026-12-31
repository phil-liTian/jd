package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 团购退款入MQ记录
 */
@Document(collection = "TuanRefundMQRecord")
public class TuanRefundMQRecord extends IncBaseEntity {

    @Field("MallId")
    private Long mallId;

    /**
     * 退款单号
     */
    @Field("RefundID")
    private String refundID;

    /**
     * 退款写入mq数据
     */
    @Field("RefundJson")
    private String refundJson;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getRefundID() {
        return refundID;
    }

    public void setRefundID(String refundID) {
        this.refundID = refundID;
    }

    public String getRefundJson() {
        return refundJson;
    }

    public void setRefundJson(String refundJson) {
        this.refundJson = refundJson;
    }
}
